using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyApi.Migrations
{
    /// <inheritdoc />
    public partial class AddApiKeyProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApiKeyProfileId",
                table: "Accounts",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "api_key_profiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    app = table.Column<string>(type: "text", nullable: false),
                    api_key_hash = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_api_key_profiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "api_key_permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    api_key_profile_id = table.Column<int>(type: "integer", nullable: false),
                    endpoint = table.Column<string>(type: "text", nullable: false),
                    can_get = table.Column<bool>(type: "boolean", nullable: false),
                    can_post = table.Column<bool>(type: "boolean", nullable: false),
                    can_put = table.Column<bool>(type: "boolean", nullable: false),
                    can_delete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_api_key_permissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_api_key_permissions_api_key_profiles_api_key_profile_id",
                        column: x => x.api_key_profile_id,
                        principalTable: "api_key_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_ApiKeyProfileId",
                table: "Accounts",
                column: "ApiKeyProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_api_key_permissions_api_key_profile_id_endpoint",
                table: "api_key_permissions",
                columns: new[] { "api_key_profile_id", "endpoint" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_api_key_profiles_app",
                table: "api_key_profiles",
                column: "app",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_api_key_profiles_ApiKeyProfileId",
                table: "Accounts",
                column: "ApiKeyProfileId",
                principalTable: "api_key_profiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_api_key_profiles_ApiKeyProfileId",
                table: "Accounts");

            migrationBuilder.DropTable(
                name: "api_key_permissions");

            migrationBuilder.DropTable(
                name: "api_key_profiles");

            migrationBuilder.DropIndex(
                name: "IX_Accounts_ApiKeyProfileId",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "ApiKeyProfileId",
                table: "Accounts");
        }
    }
}
