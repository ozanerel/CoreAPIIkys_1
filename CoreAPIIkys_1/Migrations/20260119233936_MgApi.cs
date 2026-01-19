using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreAPIIkys_1.Migrations
{
    /// <inheritdoc />
    public partial class MgApi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "jobApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: false),
                    PrivacyAccepted = table.Column<bool>(type: "bit", nullable: false),
                    CvFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApplicationStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jobApplications", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "jobApplications",
                columns: new[] { "Id", "ApplicantName", "ApplicationStatus", "CreatedDate", "CvFilePath", "DeletedDate", "Email", "PhoneNumber", "PositionId", "PrivacyAccepted", "Status", "UpdatedDate" },
                values: new object[] { 1, "Mehmet Demir", 1, new DateTime(2026, 1, 20, 2, 39, 36, 583, DateTimeKind.Local).AddTicks(6001), "CVs/MehmetDemir.pdf", null, "mehmet@example.com", "05001112233", 2, false, 1, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "jobApplications");
        }
    }
}
