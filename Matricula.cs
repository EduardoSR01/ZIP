using System;

namespace AcademiaDoZe.Models
{
    public class Matricula
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string Plano { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public string Objetivo { get; set; } = string.Empty;
        public string Restricoes { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;
        public string LaudoPath { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
