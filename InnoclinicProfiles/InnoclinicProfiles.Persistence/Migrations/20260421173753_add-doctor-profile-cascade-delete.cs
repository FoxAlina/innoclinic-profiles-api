using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnoclinicProfiles.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class adddoctorprofilecascadedelete : Migration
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

            migrationBuilder.DropForeignKey(
                name: "FK_SpecializationDoctors_GeneralProfiles_DoctorProfileId",
                table: "SpecializationDoctors");

            migrationBuilder.DropForeignKey(
                name: "FK_SpecializationDoctors_Specializations_SpecializationId",
                table: "SpecializationDoctors");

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

            migrationBuilder.AddForeignKey(
                name: "FK_SpecializationDoctors_GeneralProfiles_DoctorProfileId",
                table: "SpecializationDoctors",
                column: "DoctorProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SpecializationDoctors_Specializations_SpecializationId",
                table: "SpecializationDoctors",
                column: "SpecializationId",
                principalTable: "Specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.DropForeignKey(
                name: "FK_SpecializationDoctors_GeneralProfiles_DoctorProfileId",
                table: "SpecializationDoctors");

            migrationBuilder.DropForeignKey(
                name: "FK_SpecializationDoctors_Specializations_SpecializationId",
                table: "SpecializationDoctors");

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

            migrationBuilder.AddForeignKey(
                name: "FK_SpecializationDoctors_GeneralProfiles_DoctorProfileId",
                table: "SpecializationDoctors",
                column: "DoctorProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SpecializationDoctors_Specializations_SpecializationId",
                table: "SpecializationDoctors",
                column: "SpecializationId",
                principalTable: "Specializations",
                principalColumn: "Id");
        }
    }
}
