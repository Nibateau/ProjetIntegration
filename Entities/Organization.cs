using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Organization
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Nom { get; set; } = string.Empty;

    public ICollection<Utilisateur> Utilisateurs { get; set; } = new List<Utilisateur>();
}