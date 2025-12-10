using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChicoMVC.Migrations
{
    /// <inheritdoc />
    public partial class relacionamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PetId",
                table: "Tutor",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TutorId",
                table: "Pet",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tutor_PetId",
                table: "Tutor",
                column: "PetId",
                unique: true,
                filter: "[PetId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Tutor_Pet_PetId",
                table: "Tutor",
                column: "PetId",
                principalTable: "Pet",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tutor_Pet_PetId",
                table: "Tutor");

            migrationBuilder.DropIndex(
                name: "IX_Tutor_PetId",
                table: "Tutor");

            migrationBuilder.DropColumn(
                name: "PetId",
                table: "Tutor");

            migrationBuilder.DropColumn(
                name: "TutorId",
                table: "Pet");
        }
    }
}
