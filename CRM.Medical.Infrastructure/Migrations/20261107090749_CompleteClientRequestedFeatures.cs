using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CRM.Medical.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CompleteClientRequestedFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BackgroundColor",
                table: "subscription_packages",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "subscription_packages",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TextColor",
                table: "subscription_packages",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReminderSentAt",
                table: "slide_cards",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InsuranceCompanyId",
                table: "insurance_approval_requests",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "insurance_companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedByUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insurance_companies", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_insurance_approval_requests_InsuranceCompanyId",
                table: "insurance_approval_requests",
                column: "InsuranceCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_insurance_companies_IsActive",
                table: "insurance_companies",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_insurance_companies_Name",
                table: "insurance_companies",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_insurance_approval_requests_insurance_companies_InsuranceCo~",
                table: "insurance_approval_requests",
                column: "InsuranceCompanyId",
                principalTable: "insurance_companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_insurance_approval_requests_insurance_companies_InsuranceCo~",
                table: "insurance_approval_requests");

            migrationBuilder.DropTable(
                name: "insurance_companies");

            migrationBuilder.DropIndex(
                name: "IX_insurance_approval_requests_InsuranceCompanyId",
                table: "insurance_approval_requests");

            migrationBuilder.DropColumn(
                name: "BackgroundColor",
                table: "subscription_packages");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "subscription_packages");

            migrationBuilder.DropColumn(
                name: "TextColor",
                table: "subscription_packages");

            migrationBuilder.DropColumn(
                name: "ReminderSentAt",
                table: "slide_cards");

            migrationBuilder.DropColumn(
                name: "InsuranceCompanyId",
                table: "insurance_approval_requests");
        }
    }
}
