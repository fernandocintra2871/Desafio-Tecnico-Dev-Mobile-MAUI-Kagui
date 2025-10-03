namespace MauiAndroidApp.Models
{
    // Estrutura para capturar o nome da cor da TheColorAPI
    public class ColorApiResponse
    {
        public ColorName name { get; set; } = new ColorName();
    }

    public class ColorName
    {
        public string value { get; set; } = string.Empty;
    }
}