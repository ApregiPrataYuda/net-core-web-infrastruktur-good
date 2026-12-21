using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backendCoreNet.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuAndAccessTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ms_menu",
                columns: table => new
                {
                    id_menu = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    menu_name = table.Column<string>(type: "text", nullable: false),
                    icon = table.Column<string>(type: "text", nullable: true),
                    urutan = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ms_menu", x => x.id_menu);
                });

            migrationBuilder.CreateTable(
                name: "ms_access_menu",
                columns: table => new
                {
                    id_access_menu = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    menu_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ms_access_menu", x => x.id_access_menu);
                    table.ForeignKey(
                        name: "fk_ms_access_menu_ms_menu_menu_id",
                        column: x => x.menu_id,
                        principalTable: "ms_menu",
                        principalColumn: "id_menu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ms_access_menu_ms_users_user_id",
                        column: x => x.user_id,
                        principalTable: "ms_users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ms_submenu",
                columns: table => new
                {
                    id_sub_menu = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    menu_id = table.Column<int>(type: "integer", nullable: false),
                    sub_menu_name = table.Column<string>(type: "text", nullable: false),
                    url = table.Column<string>(type: "text", nullable: false),
                    urutan = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ms_submenu", x => x.id_sub_menu);
                    table.ForeignKey(
                        name: "fk_ms_submenu_ms_menu_menu_id",
                        column: x => x.menu_id,
                        principalTable: "ms_menu",
                        principalColumn: "id_menu",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ms_access_submenu",
                columns: table => new
                {
                    id_access_sub_menu = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    sub_menu_id = table.Column<int>(type: "integer", nullable: false),
                    can_view = table.Column<bool>(type: "boolean", nullable: false),
                    can_create = table.Column<bool>(type: "boolean", nullable: false),
                    can_update = table.Column<bool>(type: "boolean", nullable: false),
                    can_delete = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ms_access_submenu", x => x.id_access_sub_menu);
                    table.ForeignKey(
                        name: "fk_ms_access_submenu_ms_submenu_sub_menu_id",
                        column: x => x.sub_menu_id,
                        principalTable: "ms_submenu",
                        principalColumn: "id_sub_menu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ms_access_submenu_ms_users_user_id",
                        column: x => x.user_id,
                        principalTable: "ms_users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_ms_access_menu_menu_id",
                table: "ms_access_menu",
                column: "menu_id");

            migrationBuilder.CreateIndex(
                name: "ix_ms_access_menu_user_id_menu_id",
                table: "ms_access_menu",
                columns: new[] { "user_id", "menu_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ms_access_submenu_sub_menu_id",
                table: "ms_access_submenu",
                column: "sub_menu_id");

            migrationBuilder.CreateIndex(
                name: "ix_ms_access_submenu_user_id_sub_menu_id",
                table: "ms_access_submenu",
                columns: new[] { "user_id", "sub_menu_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ms_submenu_menu_id",
                table: "ms_submenu",
                column: "menu_id");

            migrationBuilder.CreateIndex(
                name: "ix_ms_submenu_url",
                table: "ms_submenu",
                column: "url",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ms_access_menu");

            migrationBuilder.DropTable(
                name: "ms_access_submenu");

            migrationBuilder.DropTable(
                name: "ms_submenu");

            migrationBuilder.DropTable(
                name: "ms_menu");
        }
    }
}
