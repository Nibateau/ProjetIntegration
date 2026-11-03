using System;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetIntegration.Entities;

public class Organisation
{
    public int Id {get; set;}

    public string Nom {get; set;}

    public List<Utilisateur> utilisateurs {get; set; } = new();

}
