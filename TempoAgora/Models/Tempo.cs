// Arquivo: Models/Tempo.cs
// Este código define a estrutura dos dados do clima para evitar avisos de compilação.
namespace TempoAgora.Models
{
    public class Weather
    {
        public string? main { get; set; }
        public string? description { get; set; }
    }

    public class Main
    {
        public double temp { get; set; }
    }

    public class Wind
    {
        public double speed { get; set; }
    }

    public class Tempo
    {
        public List<Weather>? weather { get; set; }
        public Main? main { get; set; }
        public Wind? wind { get; set; }
        public int visibility { get; set; }
    }
}