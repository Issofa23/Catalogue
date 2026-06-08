using System.ComponentModel.DataAnnotations;

namespace Produits.MVC.Models
{
    public class Produit
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$", ErrorMessage = "Le champ nom n’accepte pas les caractères spéciaux et les chiffres.")]
        [StringLength(100, ErrorMessage = "Le champ nom ne doit pas dépasser 100 caractères")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "La description du produit est obligatoire.")]
        [StringLength(250, ErrorMessage = "La description ne doit pas dépasser 250 caractères.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Le prix du produit est obligatoire.")]
        [Range(0.00, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0.")]
        [RegularExpression(@"^\d+([.,]\d{1,2})?$", ErrorMessage = "Le prix doit être un nombre décimal valide avec au plus deux décimales.")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "La quantité du produit est obligatoire.")]
        [Range(0, 150, ErrorMessage = "La quantité doit être comprise entre 0 et 150.")]
        public int Quantite { get; set; }

        [Required(ErrorMessage = "L'URL de l'image du produit est obligatoire.")]
        [RegularExpression(@"^.+\.((?i)jpg|png)$", ErrorMessage = "n’accepte que les extensions .jpg et .png.")]
        public string Image { get; set; }

        [Display(Name = "Est produit vedette")]
        public bool Vedette { get; set; }
    }
}
