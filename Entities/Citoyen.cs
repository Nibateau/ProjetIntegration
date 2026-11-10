using System.ComponentModel.DataAnnotations;

public class Citoyen : Entity
{
    public int Id { get; set; }

    [Required(ErrorMessage="Veuillez fournir votre nom !")]
    [MinLength(2, ErrorMessage = "Votre nom doit avoir plus de 2 lettres !")]
    [MaxLength(32, ErrorMessage = "Votre nom doit avoir moins de 32 lettres !")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage="Veuillez fournir votre prénom !")]
    [MinLength(2, ErrorMessage = "Votre prénom doit avoir plus de 2 lettres !")]
    [MaxLength(32, ErrorMessage = "Votre prénom doit avoir moins de 32 lettres !")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage="Veuillez fournir votre adresse courriel !")]
    [EmailAddress(ErrorMessage = "Le format de votre adresse courriel n'est pas bonne !")]
    [MaxLength(150, ErrorMessage = "Votre adresse courriel doit avoir moins de 64 lettres !")]
    public string Courriel { get; set; } = string.Empty;

    // relations : Citoyen has many Inscriptions
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}