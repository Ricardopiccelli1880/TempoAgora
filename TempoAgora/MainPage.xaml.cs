// Arquivo: MainPage.xaml.cs
// Lógica principal do aplicativo, já com sua chave de API inserida.
using Newtonsoft.Json;
using System.Net;
using TempoAgora.Models;

namespace TempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cityEntry.Text))
            {
                return;
            }

            activityIndicator.IsRunning = true;

            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    await DisplayAlert("Erro de Conexão", "Por favor, verifique sua conexão com a internet.", "OK");
                    return;
                }

                Tempo dadosDoTempo = await GetPrevisaoDoTempo(cityEntry.Text);

                if (dadosDoTempo != null)
                {
                    temperatura.Text = dadosDoTempo.main.temp.ToString("F1") + " °C";
                    ceu.Text = dadosDoTempo.weather[0].main;
                    descricao.Text = $"Descrição: {dadosDoTempo.weather[0].description}";
                    velocidadeVento.Text = $"Vento: {dadosDoTempo.wind.speed} km/h";
                    visibilidade.Text = $"Visibilidade: {dadosDoTempo.visibility / 1000.0} km";
                }
            }
            finally
            {
                activityIndicator.IsRunning = false;
            }
        }

        public async Task<Tempo> GetPrevisaoDoTempo(string cidade)
        {
            var httpClient = new HttpClient();

            try
            {
                // SUA CHAVE DE API JÁ ESTÁ INSERIDA AQUI
                string apiKey = "cd3f22731c7ee7575078d75d469fd49d";
                string url = $"https://api.openweathermap.org/data/2.5/weather?q={cidade}&units=metric&appid={apiKey}&lang=pt_br";

                HttpResponseMessage response = await httpClient.GetAsync(url);

                // Tratamento de erro para chave de API inválida ou inativa
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await DisplayAlert("Erro de API", "Sua chave de API é inválida ou ainda não está ativa. Aguarde alguns minutos e tente novamente.", "OK");
                    return null;
                }

                // Tratamento de erro para cidade não encontrada
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    await DisplayAlert("Erro de Busca", $"A cidade '{cidade}' não foi encontrada.", "OK");
                    return null;
                }

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Tempo>(content);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro Inesperado", "Ocorreu um erro: " + ex.Message, "OK");
            }

            return null;
        }
    }
}