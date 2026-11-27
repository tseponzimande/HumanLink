using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HumanLink.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CaseEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MissingPersonCases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CaseSequence = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, computedColumnSql: "'HL-' + CAST(YEAR([CreatedAt]) AS varchar(4)) + '-' + RIGHT('000000' + CAST([CaseSequence] AS varchar(10)), 6)", stored: true),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Nickname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AgeWhenMissing = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HeightCm = table.Column<int>(type: "int", nullable: true),
                    Build = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HairColour = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EyeColour = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DistinguishingMarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ClothingLastSeen = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MedicalConditions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LastSeenAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Province = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastSeenPlace = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Circumstances = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    PoliceCaseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PoliceStation = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ContactName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ShowContactPublicly = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReviewedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MissingPersonCases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MissingPersonCases_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MissingPersonCases_AspNetUsers_ReviewedById",
                        column: x => x.ReviewedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CasePhotos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MissingPersonCaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PhotoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsMain = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasePhotos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CasePhotos_MissingPersonCases_MissingPersonCaseId",
                        column: x => x.MissingPersonCaseId,
                        principalTable: "MissingPersonCases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CasePhotos_MissingPersonCaseId",
                table: "CasePhotos",
                column: "MissingPersonCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_MissingPersonCases_CaseNumber",
                table: "MissingPersonCases",
                column: "CaseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MissingPersonCases_LastSeenAt",
                table: "MissingPersonCases",
                column: "LastSeenAt");

            migrationBuilder.CreateIndex(
                name: "IX_MissingPersonCases_OwnerId",
                table: "MissingPersonCases",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_MissingPersonCases_Province_City",
                table: "MissingPersonCases",
                columns: new[] { "Province", "City" });

            migrationBuilder.CreateIndex(
                name: "IX_MissingPersonCases_ReviewedById",
                table: "MissingPersonCases",
                column: "ReviewedById");

            migrationBuilder.CreateIndex(
                name: "IX_MissingPersonCases_Status",
                table: "MissingPersonCases",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CasePhotos");

            migrationBuilder.DropTable(
                name: "MissingPersonCases");
        }
    }
}
