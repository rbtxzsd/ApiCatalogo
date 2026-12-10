using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

#nullable disable

namespace ApiCatalogo.Migrations
{
    /// <inheritdoc />
    public partial class PopulaCategorias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Insert into Categorias(NomeCategoria, ImagemUrlCategoria) Values('Bebidas', 'Bebidas.jpg')");
            migrationBuilder.Sql("Insert into Categorias(NomeCategoria, ImagemUrlCategoria) Values('Chocolate', 'Chocolate.jpg')");
            migrationBuilder.Sql("Insert into Categorias(NomeCategoria, ImagemUrlCategoria) Values('Arroz', 'Arroz.jpg')");
            migrationBuilder.Sql("Insert into Categorias(NomeCategoria, ImagemUrlCategoria) Values('Feijão', 'Feijao.jpg')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete from Categorias");
        }
    }
}
