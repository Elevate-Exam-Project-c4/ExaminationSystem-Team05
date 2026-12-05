using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Migrations
{
    /// <inheritdoc />
    public partial class AddQuizAttemptReviewTimingSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuizDurationMinutesSnapshot",
                table: "QuizAttempts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "QuizEndDateSnapshot",
                table: "QuizAttempts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuizAttempts_QuizDurationMinutesSnapshot",
                table: "QuizAttempts",
                sql: "[QuizDurationMinutesSnapshot] IS NULL OR [QuizDurationMinutesSnapshot] > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_QuizAttempts_QuizDurationMinutesSnapshot",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "QuizDurationMinutesSnapshot",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "QuizEndDateSnapshot",
                table: "QuizAttempts");
        }
    }
}
