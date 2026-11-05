public class Entity
{
    private DateTime _dateCreation = DateTime.Now;
    public DateTime DateCreation { get => _dateCreation; }

    public int Createur = 0;
    public DateTime? DateDerniereModif = null;
    public int? DernierEditeur = null;
    public bool Supprimer = false;

    public void ModifyMetadata (int? creator = null, DateTime? dateLastEdit = null, int? lastEditor = null, bool? deleted = null)
    {
        Createur = creator is null ? Createur : (int) creator;

        DateDerniereModif = dateLastEdit is null ? DateDerniereModif : dateLastEdit;

        DernierEditeur = lastEditor is null ? DernierEditeur : lastEditor;

        Supprimer = deleted is null ? Supprimer : (bool) deleted;
    }
}
