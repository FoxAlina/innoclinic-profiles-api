using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnoclinicProfiles.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class editdoctortospecializationrelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOffices_GeneralProfiles_GeneralProfileId",
                table: "ProfileOffices");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOffices_Offices_OfficeId",
                table: "ProfileOffices");

            migrationBuilder.DropTable(
                name: "DoctorSpecializations");

            migrationBuilder.DropIndex(
                name: "IX_ProfileOffices_OfficeId",
                table: "ProfileOffices");

            migrationBuilder.AlterColumn<Guid>(
                name: "OfficeId",
                table: "ProfileOffices",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "GeneralProfileId",
                table: "ProfileOffices",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateTable(
                name: "Specializations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specializations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SpecializationDoctors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    SpecializationId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecializationDoctors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpecializationDoctors_GeneralProfiles_DoctorProfileId",
                        column: x => x.DoctorProfileId,
                        principalTable: "GeneralProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SpecializationDoctors_Specializations_SpecializationId",
                        column: x => x.SpecializationId,
                        principalTable: "Specializations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOffices_OfficeId_GeneralProfileId",
                table: "ProfileOffices",
                columns: new[] { "OfficeId", "GeneralProfileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpecializationDoctors_DoctorProfileId_SpecializationId",
                table: "SpecializationDoctors",
                columns: new[] { "DoctorProfileId", "SpecializationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpecializationDoctors_Id",
                table: "SpecializationDoctors",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpecializationDoctors_SpecializationId",
                table: "SpecializationDoctors",
                column: "SpecializationId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSpecializations_Id",
                table: "Specializations",
                column: "Id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileOffices_GeneralProfiles_GeneralProfileId",
                table: "ProfileOffices",
                column: "GeneralProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileOffices_Offices_OfficeId",
                table: "ProfileOffices",
                column: "OfficeId",
                principalTable: "Offices",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOffices_GeneralProfiles_GeneralProfileId",
                table: "ProfileOffices");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOffices_Offices_OfficeId",
                table: "ProfileOffices");

            migrationBuilder.DropTable(
                name: "SpecializationDoctors");

            migrationBuilder.DropTable(
                name: "Specializations");

            migrationBuilder.DropIndex(
                name: "IX_ProfileOffices_OfficeId_GeneralProfileId",
                table: "ProfileOffices");

            migrationBuilder.AlterColumn<Guid>(
                name: "OfficeId",
                table: "ProfileOffices",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "GeneralProfileId",
                table: "ProfileOffices",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "DoctorSpecializations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorSpecializations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorSpecializations_GeneralProfiles_DoctorProfileId",
                        column: x => x.DoctorProfileId,
                        principalTable: "GeneralProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOffices_OfficeId",
                table: "ProfileOffices",
                column: "OfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSpecializations_DoctorProfileId",
                table: "DoctorSpecializations",
                column: "DoctorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSpecializations_Id",
                table: "DoctorSpecializations",
                column: "Id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileOffices_GeneralProfiles_GeneralProfileId",
                table: "ProfileOffices",
                column: "GeneralProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileOffices_Offices_OfficeId",
                table: "ProfileOffices",
                column: "OfficeId",
                principalTable: "Offices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
