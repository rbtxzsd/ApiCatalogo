using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiCatalogo.Migrations
{
    /// <inheritdoc />
    public partial class populaProdutos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AlterColumn<string>(
                name: "ImagemUrlCategoria",
                table: "Categorias",
                type: "varchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql("INSERT INTO Categorias(NomeCategoria,ImagemUrlCategoria) Values('Bebidas','Bebidas.jpg')");
            migrationBuilder.Sql("INSERT INTO Categorias(NomeCategoria,ImagemUrlCategoria) Values('Comida','Comida.jpg')");
            migrationBuilder.Sql("INSERT INTO Categorias(NomeCategoria,ImagemUrlCategoria) Values('Cereais','Cereais.jpg')");

            migrationBuilder.Sql("INSERT INTO Produtos (NomeProduto,DescricaoProduto,PrecoProduto,ImagemUrlProduto,EstoqueProduto,DataCadastroProduto,CategoriaId)" + "Values('Coca-Cola','Refrigerante coca-cola 350ml',3.50,'cocacola.jpg',50,now(),1)");
            migrationBuilder.Sql("INSERT INTO Produtos (NomeProduto,DescricaoProduto,PrecoProduto,ImagemUrlProduto,EstoqueProduto,DataCadastroProduto,CategoriaId)" + "Values('Sanduiche','Sanduiche grande',13.50,'sanduiche.jpg',10,now(),2)");
            migrationBuilder.Sql("INSERT INTO Produtos (NomeProduto,DescricaoProduto,PrecoProduto,ImagemUrlProduto,EstoqueProduto,DataCadastroProduto,CategoriaId)" + "Values('Sucrilhos','Sucrilhos 500gr',15.50,'sucrilhos.jpg',30,now(),3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete From Produtos"); 
        }
    }
}
