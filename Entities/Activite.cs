using System.ComponentModel.DataAnnotations;
using ProjetIntegration.Enums;

public class Activite : Entity
{
    public int Id { get; set; }

    [Required(ErrorMessage="Veuillez fournir un titre")]
    [StringLength(32, MinimumLength=2, ErrorMessage = "Le maximum de caractères est de 32 et le minimum est de 2.")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ ,'\-\.]+$", ErrorMessage = "Caractères invalides (spéciaux et chiffres) sur le titre.")]
    public string Titre { get; set; } = String.Empty;

    [StringLength(200, MinimumLength = 4, ErrorMessage = "Le maximum de caractères est de 200 et le minimum est de 4.")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ0-9 ,'\-\.]+$", ErrorMessage = "Caractères invalides (spéciaux) sur la description.")]
    public string Description { get; set; } = String.Empty;

    [Required(ErrorMessage="Veuillez fournir une date")]
    public DateTime DateHeure { get; set; } = DateTime.Now;

    [Required(ErrorMessage="Veuillez fournir le lieu")]
    [StringLength(128, MinimumLength=2, ErrorMessage = "Le maximum de caractères est de 128 et le minimum est de 2.")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ0-9 ,'\-\.]+$", ErrorMessage = "Caractères invalides (spéciaux et chiffres) sur le lieu.")]
    public string Lieu { get; set; } = String.Empty;

    [Required(ErrorMessage="Veuillez fournir la capacité maximale")]
    [Range(0, 100000, ErrorMessage = "Le nombre maximal de personnes est de 100000.")]
    public int CapaciteMax { get; set; } = 0;

    [EnumDataType(typeof(StatutActivité), ErrorMessage="Sélectionnez le statut de l'activité")]
    public StatutActivité Statut { get; set; }

    public string ImageRef {get; set;} = String.Empty;

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    public ICollection<ActiviteCategorie> ActiviteCategories { get; set; } = new List<ActiviteCategorie>();

    public int? ID_Organisation { get; set; }

    // override object.Equals
    public override bool Equals(Object? obj)
    {

        if (obj == null || obj is not Activite)
        {
            return false;
        }
        
        Activite act = (Activite) obj;
        return act.Id == Id && act.Titre == Titre && act.DateCreation == DateCreation;
    }
    
    // override object.GetHashCode
    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Titre, DateCreation);
    }

}