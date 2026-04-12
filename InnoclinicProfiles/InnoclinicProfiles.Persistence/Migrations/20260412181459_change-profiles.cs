using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnoclinicProfiles.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class changeprofiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSpecializations_DoctorProfiles_DoctorProfileId",
                table: "DoctorSpecializations");

            migrationBuilder.DropTable(
                name: "DoctorOffices");

            migrationBuilder.DropIndex(
                name: "IX_PatientProfiles_Id",
                table: "PatientProfiles");

            migrationBuilder.DropIndex(
                name: "IX_DoctorProfiles_Id",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "ProfileOffices");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "ProfileOffices");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "PatientProfiles");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "PatientProfiles");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "PatientProfiles");

            migrationBuilder.DropColumn(
                name: "MiddleName",
                table: "PatientProfiles");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "PatientProfiles");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "MiddleName",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "DoctorProfiles");

            migrationBuilder.RenameIndex(
                name: "IX_ProfileOffices_Id",
                table: "ProfileOffices",
                newName: "IX_DoctorOffices_Id");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "DoctorProfiles",
                newName: "CareerStartYear");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "ProfileOffices",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "GeneralProfileId",
                table: "ProfileOffices",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OfficeId",
                table: "ProfileOffices",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "PatientProfiles",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreateDateTime",
                table: "PatientProfiles",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<Guid>(
                name: "GeneralProfileId",
                table: "PatientProfiles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "DoctorProfileId",
                table: "DoctorSpecializations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "DoctorProfiles",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreateDateTime",
                table: "DoctorProfiles",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<Guid>(
                name: "GeneralProfileId",
                table: "DoctorProfiles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "GeneralProfile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProfileType = table.Column<int>(type: "integer", nullable: false),
                    FirstName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralProfile", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReceptionistProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GeneralProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceptionistProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceptionistProfiles_GeneralProfile_GeneralProfileId",
                        column: x => x.GeneralProfileId,
                        principalTable: "GeneralProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOffices_GeneralProfileId",
                table: "ProfileOffices",
                column: "GeneralProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOffices_OfficeId",
                table: "ProfileOffices",
                column: "OfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientProfiles_GeneralProfileId",
                table: "PatientProfiles",
                column: "GeneralProfileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorProfiles_GeneralProfileId",
                table: "DoctorProfiles",
                column: "GeneralProfileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GeneralProfiles_Id",
                table: "GeneralProfile",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReceptionistProfiles_GeneralProfileId",
                table: "ReceptionistProfiles",
                column: "GeneralProfileId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorProfiles_GeneralProfile_GeneralProfileId",
                table: "DoctorProfiles",
                column: "GeneralProfileId",
                principalTable: "GeneralProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSpecializations_DoctorProfiles_DoctorProfileId",
                table: "DoctorSpecializations",
                column: "DoctorProfileId",
                principalTable: "DoctorProfiles",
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
                name: "FK_ProfileOffices_Offices_OfficeId",
                table: "ProfileOffices",
                column: "OfficeId",
                principalTable: "Offices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorProfiles_GeneralProfile_GeneralProfileId",
                table: "DoctorProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSpecializations_DoctorProfiles_DoctorProfileId",
                table: "DoctorSpecializations");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientProfiles_GeneralProfile_GeneralProfileId",
                table: "PatientProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOffices_GeneralProfile_GeneralProfileId",
                table: "ProfileOffices");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOffices_Offices_OfficeId",
                table: "ProfileOffices");

            migrationBuilder.DropTable(
                name: "ReceptionistProfiles");

            migrationBuilder.DropTable(
                name: "GeneralProfile");

            migrationBuilder.DropIndex(
                name: "IX_ProfileOffices_GeneralProfileId",
                table: "ProfileOffices");

            migrationBuilder.DropIndex(
                name: "IX_ProfileOffices_OfficeId",
                table: "ProfileOffices");

            migrationBuilder.DropIndex(
                name: "IX_PatientProfiles_GeneralProfileId",
                table: "PatientProfiles");

            migrationBuilder.DropIndex(
                name: "IX_DoctorProfiles_GeneralProfileId",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "GeneralProfileId",
                table: "ProfileOffices");

            migrationBuilder.DropColumn(
                name: "OfficeId",
                table: "ProfileOffices");

            migrationBuilder.DropColumn(
                name: "GeneralProfileId",
                table: "PatientProfiles");

            migrationBuilder.DropColumn(
                name: "GeneralProfileId",
                table: "DoctorProfiles");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorOffices_Id",
                table: "ProfileOffices",
                newName: "IX_ProfileOffices_Id");

            migrationBuilder.RenameColumn(
                name: "CareerStartYear",
                table: "DoctorProfiles",
                newName: "DateOfBirth");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "ProfileOffices",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "ProfileOffices",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "ProfileOffices",
                type: "character varying(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "PatientProfiles",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreateDateTime",
                table: "PatientProfiles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "PatientProfiles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "PatientProfiles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "PatientProfiles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MiddleName",
                table: "PatientProfiles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "PatientProfiles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "DoctorProfileId",
                table: "DoctorSpecializations",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "DoctorProfiles",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreateDateTime",
                table: "DoctorProfiles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "DoctorProfiles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "DoctorProfiles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "DoctorProfiles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MiddleName",
                table: "DoctorProfiles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "DoctorProfiles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DoctorOffices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    OfficeId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    CreatorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    UpdateDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorOffices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorOffices_DoctorProfiles_DoctorProfileId",
                        column: x => x.DoctorProfileId,
                        principalTable: "DoctorProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DoctorOffices_ProfileOffices_OfficeId",
                        column: x => x.OfficeId,
                        principalTable: "ProfileOffices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientProfiles_Id",
                table: "PatientProfiles",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorProfiles_Id",
                table: "DoctorProfiles",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorOffices_DoctorProfileId",
                table: "DoctorOffices",
                column: "DoctorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorOffices_Id",
                table: "DoctorOffices",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorOffices_OfficeId",
                table: "DoctorOffices",
                column: "OfficeId");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSpecializations_DoctorProfiles_DoctorProfileId",
                table: "DoctorSpecializations",
                column: "DoctorProfileId",
                principalTable: "DoctorProfiles",
                principalColumn: "Id");
        }
    }
}
