using System.ComponentModel.DataAnnotations;

namespace Demo1.Models;

public class Film
{
    public int Id { get; set; }
    [StringLength(100)]
    [Required(ErrorMessage = "Le titre est obligatoire")]
    public string Titre { get; set; }
    [Required(ErrorMessage = "Le genre est obligatoire")]
    public string Genre { get; set; }
    [Range(1900,2030)]
    public int Annee { get; set; }
}