public class Categorie : Entity
{
    
    public int Id { get; set; }
    public string Nom = "N/D";
    public string? Description = null;

    public Categorie (string nom, string description = null)
    {
        Nom = nom;
        Description = description is null ? null : description;
    }

}