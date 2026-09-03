public class Activite
{
    public int Id { get; set; }
    public string Titre { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public DateTime DateHeure { get; set; } = DateTime.Now;
    public string Lieu { get; set; } = String.Empty;
    public int CapaciteMax { get; set; } = 0;
    public Statut Statut { get; set; }
    public string ImageRef {get; set;} = String.Empty;

    public ICollection<Inscription> Inscriptions { get; set; } = [];

}