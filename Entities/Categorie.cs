public class Categorie : Entity
{
    
    public int Id { get; set; }
    public string Nom { get; set; } = "N/D";
    public string Description { get; set; } = null!;
    public ICollection<ActiviteCategorie> ActiviteCategories { get; set; } = new List<ActiviteCategorie>();


    public Categorie (string nom, string description = null!)
    {
        Nom = nom;
        Description = description is null ? null! : description;
    }
}