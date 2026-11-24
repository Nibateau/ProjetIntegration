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

    // override object.Equals
    public override bool Equals(Object? obj)
    {

        if (obj == null || obj is not Organization)
        {
            return false;
        }
        
        Organization org = (Organization) obj;
        return org.Id == Id && org.Nom == Nom;
    }
    
    // override object.GetHashCode
    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Nom);
    }
}