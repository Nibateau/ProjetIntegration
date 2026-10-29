public class Log : Entity
{
    public int Id { get; set; }

    public int Id_Utilisateur { get; set; }

    public string NomUtilisateur { get; set; } = string.Empty;

    public Utilisateur? Utilisateur { get; set; }

    public TypeLog TypeLog { get; set; }

    public DateTime DateLog { get; set; }

    public string Commentaire { get; set; } = string.Empty;

    public Log()
    {
    }

    public Log (Utilisateur utilisateur, TypeLog typeLog, DateTime date, String commentaire)
    {
        Id_Utilisateur = utilisateur.Id;
        NomUtilisateur = utilisateur.Identifiant;
        TypeLog = typeLog;
        DateLog = date;
        Commentaire = utilisateur.Identifiant + " a effectué une action de type " + typeLog.ToString() + " de l'activité. ";
    }
}

