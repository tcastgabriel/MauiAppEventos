using System;

namespace MauiAppEventos.Models
{
    public class Evento
    {
        // Dados básicos do evento
        public string Nome { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime DataFim { get; set; } = DateTime.Today.AddDays(1);
        public int NumeroParticipantes { get; set; } = 0;
        public double CustoPorParticipante { get; set; } = 0.0;

        // Propriedades calculadas (somente leitura)
        public int DuracaoEmDias => (int)Math.Max(1, (DataFim.Date - DataInicio.Date).TotalDays);
        public double CustoTotal => NumeroParticipantes * CustoPorParticipante;
    }
}
