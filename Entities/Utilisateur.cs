using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Utilisateur : Entity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "L'identifiant est obligatoire.")]
      [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "L'identifiant doit être une adresse courriel valide.")]
    public string Identifiant { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    public string MotDePasseHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public string? Token { get; set; }

    [NotMapped]
    public bool RememberMe { get; set; } = true;

    public int? ID_Organisation { get; set; }

    [ForeignKey("ID_Organisation")]
    public Organization? Organisation { get; set; }
}