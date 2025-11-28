using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicalBookingSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeedCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "doctors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doctors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "patients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDNumber = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "timeslots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_timeslots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_timeslots_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "appointments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_appointments_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_appointments_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "doctors",
                columns: new[] { "Id", "Email", "Name", "Specialty" },
                values: new object[,]
                {
                    { new Guid("0cbe7cfb-a826-48d7-b035-6add30abe5c2"), "Selekon@Medicare.com", "DR Selekon ", "Gynecologist" },
                    { new Guid("bf3ec4b2-5fa4-4b67-918a-f14efee72c5f"), "Mathew@Medicare.com", "DR Mathew ", "General" },
                    { new Guid("f6921933-f8ed-4bc8-9cd4-12401ed09667"), "Zeelensky@Gov.com", "DR Zeelensky ", "Heart-Surgeon" }
                });

            migrationBuilder.InsertData(
                table: "patients",
                columns: new[] { "Id", "DateOfBirth", "Description", "Email", "IDNumber", "Name", "Phone" },
                values: new object[,]
                {
                    { new Guid("458e5e8e-6a06-4778-ba52-b40ebf0dd1ab"), new DateTime(2000, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Insulin", "Brian@yahoo.com", 12950570815L, "Brian", null },
                    { new Guid("7e4917d8-b3db-4cd1-b8d7-42cc45eaa6c6"), new DateTime(1990, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fever", "John@yahoo.com", 9007295057081L, "Bill", null },
                    { new Guid("924b85b8-1d98-436e-9de1-e5fe15977dbe"), new DateTime(1980, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Check-up", "Jamie@yahoo.com", 8010295057085L, "Jamie", null },
                    { new Guid("9414eaca-d2df-4462-9505-aaeca8668789"), new DateTime(2010, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cough", "Elon@yahoo.com", 1072950570828L, "Elon", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_appointments_DoctorId",
                table: "appointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_appointments_PatientId",
                table: "appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_timeslots_DoctorId",
                table: "timeslots",
                column: "DoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "appointments");

            migrationBuilder.DropTable(
                name: "timeslots");

            migrationBuilder.DropTable(
                name: "patients");

            migrationBuilder.DropTable(
                name: "doctors");
        }
    }
}
