using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;

namespace MiProyectoEF.ViewModels
{
    public class ProductoViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [Range(0, 9999)]
        public decimal Price { get; set; }

        [Range(0, 1000)]
        public int Stock { get; set; }

        public int CategoriaId { get; set; }

        public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Categorias { get; set; }



    }
}
