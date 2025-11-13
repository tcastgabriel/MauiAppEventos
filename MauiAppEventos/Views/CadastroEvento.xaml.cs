using MauiAppEventos.Models;

namespace MauiAppEventos.Views
{
    public partial class CadastroEvento : ContentPage
    {
        public CadastroEvento()
        {
            InitializeComponent();
            BindingContext = new CadastroEventoViewModel();
        }
    }

    public class CadastroEventoViewModel : BindableObject
    {
        
        private string nome;
        public string Nome
        {
            get => nome;
            set { nome = value; OnPropertyChanged(); }
        }

        private string local;
        public string Local
        {
            get => local;
            set { local = value; OnPropertyChanged(); }
        }

        private DateTime dataInicio = DateTime.Today;
        public DateTime DataInicio
        {
            get => dataInicio;
            set { dataInicio = value; OnPropertyChanged(); }
        }

        private DateTime dataFim = DateTime.Today.AddDays(1);
        public DateTime DataFim
        {
            get => dataFim;
            set { dataFim = value; OnPropertyChanged(); }
        }

        private string numeroParticipantesText;
        public string NumeroParticipantesText
        {
            get => numeroParticipantesText;
            set { numeroParticipantesText = value; OnPropertyChanged(); }
        }

        private string custoPorParticipanteText;
        public string CustoPorParticipanteText
        {
            get => custoPorParticipanteText;
            set { custoPorParticipanteText = value; OnPropertyChanged(); }
        }

        public Command CadastrarCommand { get; }

        public CadastroEventoViewModel()
        {
            CadastrarCommand = new Command(async () => await Cadastrar());
        }

        private async Task Cadastrar()
        {
            // Converte valores de texto para números
            int.TryParse(NumeroParticipantesText, out int numeroParticipantes);
            double.TryParse(CustoPorParticipanteText, out double custoPorParticipante);

            // Cria o objeto Evento com os dados inseridos
            var evento = new Evento
            {
                Nome = Nome,
                Local = Local,
                DataInicio = DataInicio,
                DataFim = DataFim,
                NumeroParticipantes = numeroParticipantes,
                CustoPorParticipante = custoPorParticipante
            };

            // Navega para a tela de resumo
            await Application.Current.MainPage.Navigation.PushAsync(new ResumoEvento(evento));
        }
    }
}
