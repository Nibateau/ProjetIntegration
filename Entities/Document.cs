using System.ComponentModel.DataAnnotations;

public class Document : Entity
{
    public int Id { get; set; }
    public int ID_Activite { get; set; }

    [Url]
    public string NomDocument { get; set; } = string.Empty;
}