using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OffsetTime.POC.Migrations
{
    /// <inheritdoc />
    public partial class AddedAEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Default");

            migrationBuilder.CreateTable(
                name: "As",
                schema: "Default",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ToTime = table.Column<DateTimeOffset>(type: "time with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_As", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "As",
                schema: "Default");
        }
    }
}
