using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnoclinicProfiles.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addprofilestatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorProfiles_GeneralProfile_GeneralProfileId",
                table: "DoctorProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientProfiles_GeneralProfile_GeneralProfileId",
                table: "PatientProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOffices_GeneralProfile_GeneralProfileId",
                table: "ProfileOffices");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceptionistProfiles_GeneralProfile_GeneralProfileId",
                table: "ReceptionistProfiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GeneralProfile",
                table: "GeneralProfile");

            migrationBuilder.RenameTable(
                name: "GeneralProfile",
                newName: "GeneralProfiles");

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "GeneralProfiles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneralProfiles",
                table: "GeneralProfiles",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorProfiles_GeneralProfiles_GeneralProfileId",
                table: "DoctorProfiles",
                column: "GeneralProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientProfiles_GeneralProfiles_GeneralProfileId",
                table: "PatientProfiles",
                column: "GeneralProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileOffices_GeneralProfiles_GeneralProfileId",
                table: "ProfileOffices",
                column: "GeneralProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceptionistProfiles_GeneralProfiles_GeneralProfileId",
                table: "ReceptionistProfiles",
                column: "GeneralProfileId",
                principalTable: "GeneralProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorProfiles_GeneralProfiles_GeneralProfileId",
                table: "DoctorProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientProfiles_GeneralProfiles_GeneralProfileId",
                table: "PatientProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOffices_GeneralProfiles_GeneralProfileId",
                table: "ProfileOffices");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceptionistProfiles_GeneralProfiles_GeneralProfileId",
                table: "ReceptionistProfiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GeneralProfiles",
                table: "GeneralProfiles");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "GeneralProfiles");

            migrationBuilder.RenameTable(
                name: "GeneralProfiles",
                newName: "GeneralProfile");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneralProfile",
                table: "GeneralProfile",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorProfiles_GeneralProfile_GeneralProfileId",
                table: "DoctorProfiles",
                column: "GeneralProfileId",
                principalTable: "GeneralProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientProfiles_GeneralProfile_GeneralProfileId",
                table: "PatientProfiles",
                column: "GeneralProfileId",
                principalTable: "GeneralProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileOffices_GeneralProfile_GeneralProfileId",
                table: "ProfileOffices",
                column: "GeneralProfileId",
                principalTable: "GeneralProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceptionistProfiles_GeneralProfile_GeneralProfileId",
                table: "ReceptionistProfiles",
                column: "GeneralProfileId",
                principalTable: "GeneralProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
