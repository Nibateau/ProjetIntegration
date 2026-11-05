using System;
namespace ProjetIntegration.Entities;

public class Metadata
{
    public int Createur_int {get; set; }

    public DateTime DateDernierModif {get; set; }

    public int DernierEditeur_int {get; set; }

    // supprimer = 0(supprimer) ou 1(non supprimer)
    public int Supprimer {get; set;}
}
