using System.ComponentModel.DataAnnotations;
public class Inscription
{
    public int Id { get; set; }
    public int ID_Activite { get; set; }
    public Activite? Activite { get; set; }
    public int ID_Citoyen { get; set; }
    public Citoyen? Citoyen { get; set; }
    public DateTime DateInscription { get; set; } = DateTime.Now;
    public Statut Statut { get; set; }
    public string? Token { get; set; }


    public Inscription(int id_Activite, int id_Citoyen, Statut statut)
    {
        ID_Activite = id_Activite;
        ID_Citoyen = id_Citoyen;
        Statut = statut;
    }

    private Inscription() {}

    
}