using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnoclinicProfiles.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addgeneralprofileinheritance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSpecializations_DoctorProfiles_DoctorProfileId",
                table: "DoctorSpecializations");

            migrationBuilder.DropTable(
                name: "DoctorProfiles");

            migrationBuilder.DropTable(
                name: "PatientProfiles");

            migrationBuilder.DropTable(
                name: "ReceptionistProfiles");

            migrationBuilder.AddColumn<DateTime>(
                name: "CareerStartYear",
                table: "GeneralProfiles",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "GeneralProfiles",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSpecializations_GeneralProfiles_DoctorProfileId",
                table: "DoctorSpecializations",
                column: "DoctorProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSpecializations_GeneralProfiles_DoctorProfileId",
                table: "DoctorSpecializations");

            migrationBuilder.DropColumn(
                name: "CareerStartYear",
                table: "GeneralProfiles");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "GeneralProfiles");

            migrationBuilder.CreateTable(
                name: "DoctorProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GeneralProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CareerStartYear = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorProfiles_GeneralProfiles_GeneralProfileId",
                        column: x => x.GeneralProfileId,
                        principalTable: "GeneralProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GeneralProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientProfiles_GeneralProfiles_GeneralProfileId",
                        column: x => x.GeneralProfileId,
                        principalTable: "GeneralProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReceptionistProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GeneralProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceptionistProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceptionistProfiles_GeneralProfiles_GeneralProfileId",
                        column: x => x.GeneralProfileId,
                        principalTable: "GeneralProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DoctorProfiles_GeneralProfileId",
                table: "DoctorProfiles",
                column: "GeneralProfileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientProfiles_GeneralProfileId",
                table: "PatientProfiles",
                column: "GeneralProfileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReceptionistProfiles_GeneralProfileId",
                table: "ReceptionistProfiles",
                column: "GeneralProfileId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSpecializations_DoctorProfiles_DoctorProfileId",
                table: "DoctorSpecializations",
                column: "DoctorProfileId",
                principalTable: "DoctorProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
