using System;

namespace ProjetIntegration.Entities;

public class Option
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public Question? Question { get; set; }
    public string Valeur { get; set; } = "";
}
