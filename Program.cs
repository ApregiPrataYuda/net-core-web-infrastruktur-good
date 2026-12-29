using System.Security.Claims;
using System.Text;
using System.Text.Json;
using backendCoreNet.Data;
using backendCoreNet.Helpers;
using backendCoreNet.Middleware;
using backendCoreNet.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;                              // BARU: tipe untuk skema keamanan Swagger

var builder = WebApplication.CreateBuilder(args);

// ============ BAGIAN 1: DAFTARKAN LAYANAN (DI) ============

builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        .UseSnakeCaseNamingConvention());

// Pengaturan dari konfigurasi (appsettings.json + User Secrets)
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
builder.Services.Configure<PasswordResetSettings>(builder.Configuration.GetSection("PasswordReset"));

// Service
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<ISubMenuService, SubMenuService>();
builder.Services.AddScoped<IAccessService, AccessService>();
builder.Services.AddScoped<IUserService, UserService>();  

// Baca pengaturan JWT langsung (dibutuhkan untuk menyusun aturan pemeriksaan token)
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
          ?? throw new InvalidOperationException("Bagian 'Jwt' belum ada di konfigurasi.");
if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key belum diatur (User Secrets) atau kurang dari 32 karakter.");

// Autentikasi: "cara server memeriksa siapa kamu" = membaca token JWT dari header Authorization
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = true;   // Nama claim di token dipetakan kembali ke ClaimTypes.*

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ClockSkew = TimeSpan.Zero,
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };

        // Respons JSON yang jelas untuk 401 dan 403 (bukan body kosong)
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();

                var message = context.AuthenticateFailure is SecurityTokenExpiredException
                    ? "Token sudah kedaluwarsa, silakan login ulang."
                    : string.IsNullOrEmpty(context.Request.Headers.Authorization)
                        ? "Token tidak ditemukan. Silakan login terlebih dahulu."
                        : "Token tidak valid.";

                await WriteJson(context.Response, StatusCodes.Status401Unauthorized, message);
            },
            OnForbidden = async context =>
            {
                await WriteJson(context.Response, StatusCodes.Status403Forbidden,
                    "Anda tidak memiliki izin untuk mengakses ini.");
            }
        };
    });

builder.Services.AddAuthorization();

// Controller + format error validasi DTO yang seragam dengan ApiResponse
builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Dipanggil otomatis oleh [ApiController] ketika DTO tidak lolos validasi
        // ([Required], [StringLength], [Range], [EmailAddress], dst.)
        options.InvalidModelStateResponseFactory = context =>
        {
            // Kumpulkan semua pesan error per field: { "menuName": ["Nama menu wajib diisi"], ... }
            var errors = context.ModelState
                .Where(e => e.Value != null && e.Value.Errors.Count > 0)
                .ToDictionary(
                    e => JsonNamingPolicy.CamelCase.ConvertName(e.Key),   // MenuName -> menuName
                    e => e.Value!.Errors
                        .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage) ? "Nilai tidak valid." : x.ErrorMessage)
                        .ToArray());

            // Pesan utama = error pertama, supaya frontend bisa langsung menampilkannya
            var firstMessage = errors.Values.SelectMany(v => v).FirstOrDefault()
                               ?? "Data yang dikirim tidak valid.";

            var body = new ApiResponse<Dictionary<string, string[]>>
            {
                Success = false,
                Message = firstMessage,
                Data = errors
            };

            return new BadRequestObjectResult(body);   // HTTP 400
        };
    });

// BARU: Swagger = halaman web untuk mencoba API
builder.Services.AddEndpointsApiExplorer();            // Agar Swagger bisa menemukan semua endpoint
builder.Services.AddSwaggerGen(options =>
{
    // Mendefinisikan skema "Bearer": token JWT dikirim lewat header Authorization
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Tempel access token saja (tanpa kata 'Bearer')."
    });

    // Menandai bahwa endpoint memakai skema Bearer tadi
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

// ============ BAGIAN 2: SUSUN PIPELINE REQUEST ============

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();   // 1. Paling atas: tangkap error

if (app.Environment.IsDevelopment())                // BARU: Swagger hanya tampil saat pengembangan
{
    app.UseSwagger();                               // Membuat berkas JSON dokumentasi
    app.UseSwaggerUI();                             // Halaman web di /swagger
}

app.UseAuthentication();                            // 2. Baca token: "siapa kamu?"
app.UseAuthorization();                             // 3. Cek [Authorize]: "boleh masuk?"
app.MapControllers();                               // 4. Controller

app.Run();

// Fungsi bantu: tulis respons JSON seragam
static async Task WriteJson(HttpResponse response, int statusCode, string message)
{
    response.StatusCode = statusCode;
    response.ContentType = "application/json";
    var json = JsonSerializer.Serialize(ApiResponse<object>.Fail(message),
        new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
    await response.WriteAsync(json);
}