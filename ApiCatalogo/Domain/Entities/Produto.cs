using ApiCatalogo.Domain.Validations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ApiCatalogo.Domain.Entities;

public class Produto
{
    public int ProdutoId { get; set; }
    
    [Required]
    [FirstLetterMustBeUpperCase]
    public string? NomeProduto { get; set; }
   
    [Required]
    [StringLength(300)]
    public string? DescricaoProduto { get; set; }
    
    [Required]
    [Column(TypeName ="decimal(10,2)")]
    public decimal PrecoProduto { get; set; }
    
    [Required]
    [StringLength(300)]
    public string? ImagemUrlProduto { get; set; }
    public float EstoqueProduto { get; set; }
    public DateTime DataCadastroProduto { get; set; }
    public int CategoriaId { get; set; }
   
    [JsonIgnore]
    public Categoria? Categoria { get; set; }
}
    