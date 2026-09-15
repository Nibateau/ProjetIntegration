using System.ComponentModel.DataAnnotations;

public class Citoyen
{
    public int Id { get; set; }

    [Required(ErrorMessage="Veuillez fournir votre nom")]
    [StringLength(32, MinimumLength =2)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage="Veuillez fournir votre prénom")]
    [StringLength(32, MinimumLength=2)]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage="Veuillez fournir votre adresse courriel")]
    [EmailAddress]
    public string Courriel { get; set; } = string.Empty;

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}