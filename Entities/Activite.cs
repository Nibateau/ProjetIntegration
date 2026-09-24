using System.ComponentModel.DataAnnotations;
using ProjetIntegration.Enums;

public class Activite
{
    public int Id { get; set; }

    [Required(ErrorMessage="Veuillez fournir un titre")]
    [StringLength(64, MinimumLength=2)]
    public string Titre { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;

    [Required(ErrorMessage="Veuillez fournir une date")]
    public DateTime DateHeure { get; set; } = DateTime.Now;

    [Required(ErrorMessage="Veuillez fournir le lieu")]
    [StringLength(64, MinimumLength=5)]
    public string Lieu { get; set; } = String.Empty;

    [Required(ErrorMessage="Veuillez fournir la capacité maximale")]
    [Range(0, 99999)]
    public int CapaciteMax { get; set; } = 0;

    [EnumDataType(typeof(StatutActivité), ErrorMessage="Sélectionnez le statut de l'activité")]
    public StatutActivité Statut { get; set; }

    [Url]
    public string ImageRef {get; set;} = String.Empty;

    // relations : Activity has many Inscriptions
    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();

}