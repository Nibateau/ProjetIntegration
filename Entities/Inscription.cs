using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjetIntegration.Enums;
public class Inscription
{
    public int Id { get; set; }
    [ForeignKey(nameof(Activite))]
    public int ID_Activite { get; set; }
    public Activite Activite { get; set; } = null!;
    [ForeignKey(nameof(Citoyen))]
    public int ID_Citoyen { get; set; }
    public Citoyen Citoyen { get; set; } = null!;
    public DateTime DateInscription { get; set; } = DateTime.Now;
    public StatutInscription Statut { get; set; }
    public Statut Statut { get; set; }
    public string Token { get; set; } = "";
}