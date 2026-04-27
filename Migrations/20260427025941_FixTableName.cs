using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimuVeterianaria.Migrations
{
    /// <inheritdoc />
    public partial class FixTableName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bloqueoMascotas_mascotas_Mascota_id",
                table: "bloqueoMascotas");

            migrationBuilder.DropForeignKey(
                name: "FK_Citas_mascotas_Mascota_id",
                table: "Citas");

            migrationBuilder.DropForeignKey(
                name: "FK_mascotas_propietarios_Propietario_id",
                table: "mascotas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_propietarios",
                table: "propietarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_mascotas",
                table: "mascotas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_bloqueoMascotas",
                table: "bloqueoMascotas");

            migrationBuilder.RenameTable(
                name: "propietarios",
                newName: "Propietarios");

            migrationBuilder.RenameTable(
                name: "mascotas",
                newName: "Mascotas");

            migrationBuilder.RenameTable(
                name: "bloqueoMascotas",
                newName: "BloqueoMascotas");

            migrationBuilder.RenameIndex(
                name: "IX_propietarios_Email",
                table: "Propietarios",
                newName: "IX_Propietarios_Email");

            migrationBuilder.RenameIndex(
                name: "IX_propietarios_Documento",
                table: "Propietarios",
                newName: "IX_Propietarios_Documento");

            migrationBuilder.RenameIndex(
                name: "IX_mascotas_Propietario_id",
                table: "Mascotas",
                newName: "IX_Mascotas_Propietario_id");

            migrationBuilder.RenameIndex(
                name: "IX_bloqueoMascotas_Mascota_id",
                table: "BloqueoMascotas",
                newName: "IX_BloqueoMascotas_Mascota_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Propietarios",
                table: "Propietarios",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Mascotas",
                table: "Mascotas",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BloqueoMascotas",
                table: "BloqueoMascotas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BloqueoMascotas_Mascotas_Mascota_id",
                table: "BloqueoMascotas",
                column: "Mascota_id",
                principalTable: "Mascotas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Citas_Mascotas_Mascota_id",
                table: "Citas",
                column: "Mascota_id",
                principalTable: "Mascotas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Mascotas_Propietarios_Propietario_id",
                table: "Mascotas",
                column: "Propietario_id",
                principalTable: "Propietarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BloqueoMascotas_Mascotas_Mascota_id",
                table: "BloqueoMascotas");

            migrationBuilder.DropForeignKey(
                name: "FK_Citas_Mascotas_Mascota_id",
                table: "Citas");

            migrationBuilder.DropForeignKey(
                name: "FK_Mascotas_Propietarios_Propietario_id",
                table: "Mascotas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Propietarios",
                table: "Propietarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Mascotas",
                table: "Mascotas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BloqueoMascotas",
                table: "BloqueoMascotas");

            migrationBuilder.RenameTable(
                name: "Propietarios",
                newName: "propietarios");

            migrationBuilder.RenameTable(
                name: "Mascotas",
                newName: "mascotas");

            migrationBuilder.RenameTable(
                name: "BloqueoMascotas",
                newName: "bloqueoMascotas");

            migrationBuilder.RenameIndex(
                name: "IX_Propietarios_Email",
                table: "propietarios",
                newName: "IX_propietarios_Email");

            migrationBuilder.RenameIndex(
                name: "IX_Propietarios_Documento",
                table: "propietarios",
                newName: "IX_propietarios_Documento");

            migrationBuilder.RenameIndex(
                name: "IX_Mascotas_Propietario_id",
                table: "mascotas",
                newName: "IX_mascotas_Propietario_id");

            migrationBuilder.RenameIndex(
                name: "IX_BloqueoMascotas_Mascota_id",
                table: "bloqueoMascotas",
                newName: "IX_bloqueoMascotas_Mascota_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_propietarios",
                table: "propietarios",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_mascotas",
                table: "mascotas",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_bloqueoMascotas",
                table: "bloqueoMascotas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_bloqueoMascotas_mascotas_Mascota_id",
                table: "bloqueoMascotas",
                column: "Mascota_id",
                principalTable: "mascotas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Citas_mascotas_Mascota_id",
                table: "Citas",
                column: "Mascota_id",
                principalTable: "mascotas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_mascotas_propietarios_Propietario_id",
                table: "mascotas",
                column: "Propietario_id",
                principalTable: "propietarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
