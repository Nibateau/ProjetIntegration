public class Inscription
{

    public Inscription(int _idActivite, int _idCitoyen, Statut _statut)
    {
        ID_Activite = _idActivite;
        ID_Citoyen = _idCitoyen;
        Statut = _statut;
    }

    public int Id { get; set; }
    public int ID_Activite { get; set; }
    public Activite Activite { get; set; } = null!;
    public int ID_Citoyen { get; set; }
    public Citoyen Citoyen { get; set; } = null!;
    public DateTime DateInscription { get; set; } = DateTime.Now;
    public Statut Statut { get; set; }
}