public class Log
{
    public int Id { get; set; }
    public int ID_Activite { get; set; }
    public string Identifiant_Utilisateur { get; set; } = string.Empty;
    public TypeLog TypeLog { get; set; }
    public DateTime DateLog { get; set; }
    public string Commentaire { get; set; } = string.Empty;
    
}