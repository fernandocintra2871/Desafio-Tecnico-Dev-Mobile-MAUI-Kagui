namespace MauiAndroidApp.Models
{
    public class ChaveCor
    {
        public string HEX { get; set; } = string.Empty;
        public string COR { get; set; } = string.Empty;
        public string COMPONENTE { get; set; } = string.Empty;

        // Construtor
        public ChaveCor(string cor, string componente)
        {
            COR = cor;
            COMPONENTE = componente;
        }

        public ChaveCor() { }
    }
}