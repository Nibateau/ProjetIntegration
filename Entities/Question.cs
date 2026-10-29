using System;
using ProjetIntegration.Enums;

namespace ProjetIntegration.Entities;

public class Question
{
    public int Id { get; set; }
    public int Id_Formulaire { get; set; }
    public Formulaire? Formulaire { get; set; }
    public int Ordre { get; set; }

    public EnumFormulaire Type { get; set; }
    public string Libelle { get; set; } = "";
    public string Finalite { get; set; } = "";  
    public bool EstObligatoire { get; set; }

    // Paramètres de validation avec les types
    public int? LongueurMin { get; set; }
    public int? LongueurMax { get; set; }
    public string? FormatRegex { get; set; }
    public string? ExtensionsPermisesPhotos { get; set; }  // ex : ".pdf,.jpg"
    public int? TailleMaxMo { get; set; }

    public List<Option> Options { get; set; } = new();
}
