public class Categorie : Entity
{
    
    public int Id { get; set; }
    public string Nom { get; set; } = "N/D";
    public ICollection<ActiviteCategorie> ActiviteCategories { get; set; } = new List<ActiviteCategorie>();


    public Categorie (string nom)
    {
        Nom = nom;
    }
}