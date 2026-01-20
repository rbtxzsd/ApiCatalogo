using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiCatalogo.Domain.Entities;

public class Categoria
{
    public Categoria()
    {
        Produtos = new Collection<Produto>();
    }
    public int CategoriaId { get; set; }
    
    [Required]
    [StringLength(80)]
    public string? NomeCategoria { get; set; }
    
    [Required]
    [StringLength(300)]
    public string? ImagemUrlCategoria { get; set; }
   
    
    public ICollection<Produto>? Produtos{ get; set; }
}
