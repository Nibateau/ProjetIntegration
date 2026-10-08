using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjetIntegration.Enums;
public class Inscription
{
    public int Id { get; set; }

    [ForeignKey(nameof(Activite))]
    public int ID_Activite { get; set; }
    public Activite Activite { get; set; } = new Activite();

    [ForeignKey(nameof(Citoyen))]
    public int ID_Citoyen { get; set; }
    
    public Citoyen? Citoyen { get; set; }
    public DateTime DateInscription { get; set; } = DateTime.Now;
    public string? Token { get; set; }

    public StatutInscription Statut { get; set; }

    private Inscription() {}

    public Inscription(int id_Activite, int id_Citoyen, DateTime dateInscription, string token, StatutInscription statut)
    {
        ID_Activite = id_Activite;
        ID_Citoyen = id_Citoyen;
        DateInscription = dateInscription;
        Token = token;
        Statut = statut;
    }
    public Inscription(int id_Activite, int id_Citoyen, StatutInscription statut)
    {
        ID_Activite = id_Activite;
        ID_Citoyen = id_Citoyen;
        Statut = statut;
    }



}