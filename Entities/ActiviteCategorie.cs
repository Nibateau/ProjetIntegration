

public class ActiviteCategorie : Entity
{
    public int ID_Activite { get; set; }
    public Activite Activite { get; set; } = null!;

    public int ID_Categorie { get; set; }
    public Categorie Categorie { get; set; } = null!;

    public ActiviteCategorie()
    {
        
    }

    public ActiviteCategorie(int idActivite, int categorie)
    {
        ID_Activite = idActivite;
        ID_Categorie = categorie;
    }




}