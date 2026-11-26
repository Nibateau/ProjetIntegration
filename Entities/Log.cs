public class Log : Entity
{
    public int Id { get; set; }

    public int Id_Utilisateur { get; set; }

    public string NomUtilisateur { get; set; }

    public Utilisateur? Utilisateur { get; set; }

    public TypeLog TypeLog { get; set; }

    public string Commentaire { get; set; }

    public Log() {}

    public Log (Utilisateur utilisateur, TypeLog typeLog, string commentaire)
    {
        Id_Utilisateur = utilisateur.Id;
        NomUtilisateur = utilisateur.Identifiant;
        TypeLog = typeLog;

        Commentaire = commentaire is null ? utilisateur.Identifiant + " a effectué une action de type " + typeLog.ToString() : commentaire;
    }

    public Log (TypeLog typeLog, string commentaire, int id = 0, string identifiant = "root")
    {
        Id_Utilisateur = id;
        NomUtilisateur = identifiant;
        TypeLog = typeLog;

        Commentaire = commentaire is null ? identifiant + " a effectué une action de type " + typeLog.ToString() : commentaire;
    }
}

