using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task12th_OneToOneRelationship_UttamMishra.Migrations
{
    /// <inheritdoc />
    public partial class Task12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    Personal = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Personal);
                });

            migrationBuilder.CreateTable(
                name: "Passports",
                columns: table => new
                {
                    Personal = table.Column<int>(type: "int", nullable: false),
                    PassportNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Passports", x => x.Personal);
                    table.ForeignKey(
                        name: "FK_Passports_People_Personal",
                        column: x => x.Personal,
                        principalTable: "People",
                        principalColumn: "Personal",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Passports");

            migrationBuilder.DropTable(
                name: "People");
        }
    }
}
