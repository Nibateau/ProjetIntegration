public class Citoyen
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Courriel { get; set; } = string.Empty;

    public ICollection<Inscription> Inscriptions { get; set; } = [];
}