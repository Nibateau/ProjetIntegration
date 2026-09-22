using System.ComponentModel.DataAnnotations;
public class Inscription
{
    public int Id { get; set; }
    public int ID_Activite { get; set; }
    public Activite Activite { get; set; } = null!;
    public int ID_Citoyen { get; set; }
    public Citoyen Citoyen { get; set; } = null!;
    public DateTime DateInscription { get; set; } = DateTime.Now;
    public Statut Statut { get; set; }
    public string Token { get; set; } = "";
}