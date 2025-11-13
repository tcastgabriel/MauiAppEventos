using MauiAppEventos.Models;

namespace MauiAppEventos.Views
{
    public partial class ResumoEvento : ContentPage
    {
        public ResumoEvento(Evento evento)
        {
            InitializeComponent();
            BindingContext = new ResumoEventoViewModel(evento);
        }
    }

    public class ResumoEventoViewModel
    {
        public Evento Evento { get; set; }
        public Command VoltarCommand { get; }

        public string Nome => Evento.Nome;
        public string Local => Evento.Local;
        public DateTime DataInicio => Evento.DataInicio;
        public DateTime DataFim => Evento.DataFim;
        public int DuracaoDias => Evento.DuracaoEmDias;
        public int NumeroParticipantes => Evento.NumeroParticipantes;
        public double CustoPorParticipante => Evento.CustoPorParticipante;
        public double CustoTotal => Evento.CustoTotal;

        public ResumoEventoViewModel(Evento evento)
        {
            Evento = evento ?? new Evento();
            VoltarCommand = new Command(async () => await Voltar());
        }

        private async Task Voltar()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }
}
