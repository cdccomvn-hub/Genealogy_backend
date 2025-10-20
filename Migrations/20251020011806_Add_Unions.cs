using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiaPha.Api.Migrations
{
    /// <inheritdoc />
    public partial class Add_Unions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_person_names_persons_PersonId",
                table: "person_names");

            migrationBuilder.RenameColumn(
                name: "Slug",
                table: "tenants",
                newName: "slug");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "tenants",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "tenants",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "tenants",
                newName: "tenant_id");

            migrationBuilder.RenameIndex(
                name: "IX_tenants_Slug",
                table: "tenants",
                newName: "IX_tenants_slug");

            migrationBuilder.RenameColumn(
                name: "Surname",
                table: "persons",
                newName: "surname");

            migrationBuilder.RenameColumn(
                name: "Sex",
                table: "persons",
                newName: "sex");

            migrationBuilder.RenameColumn(
                name: "Notes",
                table: "persons",
                newName: "notes");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "persons",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "persons",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "PrivacyLevel",
                table: "persons",
                newName: "privacy_level");

            migrationBuilder.RenameColumn(
                name: "NameLocal",
                table: "persons",
                newName: "name_local");

            migrationBuilder.RenameColumn(
                name: "MiddleName",
                table: "persons",
                newName: "middle_name");

            migrationBuilder.RenameColumn(
                name: "GivenName",
                table: "persons",
                newName: "given_name");

            migrationBuilder.RenameColumn(
                name: "DeathDatePrecision",
                table: "persons",
                newName: "death_date_precision");

            migrationBuilder.RenameColumn(
                name: "DeathDate",
                table: "persons",
                newName: "death_date");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "persons",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "BirthDatePrecision",
                table: "persons",
                newName: "birth_date_precision");

            migrationBuilder.RenameColumn(
                name: "BirthDate",
                table: "persons",
                newName: "birth_date");

            migrationBuilder.RenameColumn(
                name: "PersonId",
                table: "persons",
                newName: "person_id");

            migrationBuilder.RenameIndex(
                name: "IX_persons_TenantId",
                table: "persons",
                newName: "IX_persons_tenant_id");

            migrationBuilder.RenameIndex(
                name: "IX_persons_Surname_GivenName",
                table: "persons",
                newName: "IX_persons_surname_given_name");

            migrationBuilder.RenameColumn(
                name: "Script",
                table: "person_names",
                newName: "script");

            migrationBuilder.RenameColumn(
                name: "PersonId",
                table: "person_names",
                newName: "person_id");

            migrationBuilder.RenameColumn(
                name: "NameType",
                table: "person_names",
                newName: "name_type");

            migrationBuilder.RenameColumn(
                name: "IsPrimary",
                table: "person_names",
                newName: "is_primary");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "person_names",
                newName: "full_name");

            migrationBuilder.RenameColumn(
                name: "NameId",
                table: "person_names",
                newName: "name_id");

            migrationBuilder.RenameIndex(
                name: "IX_person_names_PersonId_IsPrimary",
                table: "person_names",
                newName: "IX_person_names_person_id_is_primary");

            migrationBuilder.RenameIndex(
                name: "IX_person_names_PersonId",
                table: "person_names",
                newName: "IX_person_names_person_id");

            migrationBuilder.AlterColumn<string>(
                name: "notes",
                table: "persons",
                type: "text",
                nullable: true,
                collation: "utf8mb4_unicode_520_ci",
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:Collation", "utf8mb4_unicode_520_ci");

            migrationBuilder.CreateTable(
                name: "unions",
                columns: table => new
                {
                    union_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    partner1_id = table.Column<long>(type: "bigint", nullable: false),
                    partner2_id = table.Column<long>(type: "bigint", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    union_type = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false, collation: "utf8mb4_unicode_520_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    notes = table.Column<string>(type: "text", nullable: true, collation: "utf8mb4_unicode_520_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unions", x => x.union_id);
                    table.ForeignKey(
                        name: "FK_unions_persons_partner1_id",
                        column: x => x.partner1_id,
                        principalTable: "persons",
                        principalColumn: "person_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_unions_persons_partner2_id",
                        column: x => x.partner2_id,
                        principalTable: "persons",
                        principalColumn: "person_id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_unicode_520_ci");

            migrationBuilder.CreateIndex(
                name: "IX_unions_partner1_id",
                table: "unions",
                column: "partner1_id");

            migrationBuilder.CreateIndex(
                name: "IX_unions_partner2_id",
                table: "unions",
                column: "partner2_id");

            migrationBuilder.CreateIndex(
                name: "IX_unions_tenant_id_partner1_id_partner2_id_start_date",
                table: "unions",
                columns: new[] { "tenant_id", "partner1_id", "partner2_id", "start_date" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_person_names_persons_person_id",
                table: "person_names",
                column: "person_id",
                principalTable: "persons",
                principalColumn: "person_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_person_names_persons_person_id",
                table: "person_names");

            migrationBuilder.DropTable(
                name: "unions");

            migrationBuilder.RenameColumn(
                name: "slug",
                table: "tenants",
                newName: "Slug");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "tenants",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "tenants",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "tenants",
                newName: "TenantId");

            migrationBuilder.RenameIndex(
                name: "IX_tenants_slug",
                table: "tenants",
                newName: "IX_tenants_Slug");

            migrationBuilder.RenameColumn(
                name: "surname",
                table: "persons",
                newName: "Surname");

            migrationBuilder.RenameColumn(
                name: "sex",
                table: "persons",
                newName: "Sex");

            migrationBuilder.RenameColumn(
                name: "notes",
                table: "persons",
                newName: "Notes");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "persons",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "persons",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "privacy_level",
                table: "persons",
                newName: "PrivacyLevel");

            migrationBuilder.RenameColumn(
                name: "name_local",
                table: "persons",
                newName: "NameLocal");

            migrationBuilder.RenameColumn(
                name: "middle_name",
                table: "persons",
                newName: "MiddleName");

            migrationBuilder.RenameColumn(
                name: "given_name",
                table: "persons",
                newName: "GivenName");

            migrationBuilder.RenameColumn(
                name: "death_date_precision",
                table: "persons",
                newName: "DeathDatePrecision");

            migrationBuilder.RenameColumn(
                name: "death_date",
                table: "persons",
                newName: "DeathDate");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "persons",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "birth_date_precision",
                table: "persons",
                newName: "BirthDatePrecision");

            migrationBuilder.RenameColumn(
                name: "birth_date",
                table: "persons",
                newName: "BirthDate");

            migrationBuilder.RenameColumn(
                name: "person_id",
                table: "persons",
                newName: "PersonId");

            migrationBuilder.RenameIndex(
                name: "IX_persons_tenant_id",
                table: "persons",
                newName: "IX_persons_TenantId");

            migrationBuilder.RenameIndex(
                name: "IX_persons_surname_given_name",
                table: "persons",
                newName: "IX_persons_Surname_GivenName");

            migrationBuilder.RenameColumn(
                name: "script",
                table: "person_names",
                newName: "Script");

            migrationBuilder.RenameColumn(
                name: "person_id",
                table: "person_names",
                newName: "PersonId");

            migrationBuilder.RenameColumn(
                name: "name_type",
                table: "person_names",
                newName: "NameType");

            migrationBuilder.RenameColumn(
                name: "is_primary",
                table: "person_names",
                newName: "IsPrimary");

            migrationBuilder.RenameColumn(
                name: "full_name",
                table: "person_names",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "name_id",
                table: "person_names",
                newName: "NameId");

            migrationBuilder.RenameIndex(
                name: "IX_person_names_person_id_is_primary",
                table: "person_names",
                newName: "IX_person_names_PersonId_IsPrimary");

            migrationBuilder.RenameIndex(
                name: "IX_person_names_person_id",
                table: "person_names",
                newName: "IX_person_names_PersonId");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "persons",
                type: "longtext",
                nullable: true,
                collation: "utf8mb4_unicode_520_ci",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:Collation", "utf8mb4_unicode_520_ci");

            migrationBuilder.AddForeignKey(
                name: "FK_person_names_persons_PersonId",
                table: "person_names",
                column: "PersonId",
                principalTable: "persons",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
