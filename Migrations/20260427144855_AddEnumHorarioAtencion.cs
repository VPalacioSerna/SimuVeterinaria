using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimuVeterianaria.Migrations
{
    /// <inheritdoc />
    public partial class AddEnumHorarioAtencion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Dia",
                table: "HorarioAtenciones",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Dia",
                table: "HorarioAtenciones");
        }
    }
}
