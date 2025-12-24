using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VoteMaster.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbCountries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbCountries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbExperienceLevels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExperienceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbExperienceLevels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbJobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbVote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StartDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "DateTime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbVote", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbVoteOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VoteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbVoteOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbVoteOptions_TbVote_VoteId",
                        column: x => x.VoteId,
                        principalTable: "TbVote",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TbVoteResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    ExperienceLevelId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    VoteOptionId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VoteDate = table.Column<DateTime>(type: "DateTime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbVoteResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbVoteResults_TbCountries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "TbCountries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbVoteResults_TbExperienceLevels_ExperienceLevelId",
                        column: x => x.ExperienceLevelId,
                        principalTable: "TbExperienceLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbVoteResults_TbJobs_JobId",
                        column: x => x.JobId,
                        principalTable: "TbJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbVoteResults_TbVoteOptions_VoteOptionId",
                        column: x => x.VoteOptionId,
                        principalTable: "TbVoteOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbVoteOptions_VoteId",
                table: "TbVoteOptions",
                column: "VoteId");

            migrationBuilder.CreateIndex(
                name: "IX_TbVoteResults_CountryId",
                table: "TbVoteResults",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_TbVoteResults_ExperienceLevelId",
                table: "TbVoteResults",
                column: "ExperienceLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_TbVoteResults_JobId",
                table: "TbVoteResults",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_TbVoteResults_VoteOptionId",
                table: "TbVoteResults",
                column: "VoteOptionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbVoteResults");

            migrationBuilder.DropTable(
                name: "TbCountries");

            migrationBuilder.DropTable(
                name: "TbExperienceLevels");

            migrationBuilder.DropTable(
                name: "TbJobs");

            migrationBuilder.DropTable(
                name: "TbVoteOptions");

            migrationBuilder.DropTable(
                name: "TbVote");
        }
    }
}
