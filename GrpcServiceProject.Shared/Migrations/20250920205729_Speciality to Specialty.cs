using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrpcServiceProject.Shared.Migrations
{
    /// <inheritdoc />
    public partial class SpecialitytoSpecialty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Speciality",
                table: "Students",
                newName: "Specialty");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Specialty",
                table: "Students",
                newName: "Speciality");
        }
    }
}
