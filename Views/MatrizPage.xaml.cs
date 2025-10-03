using System.Text;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace MauiAndroidApp // VERIFIQUE: Este namespace deve ser o mesmo do seu x:Class no XAML
{
    public partial class MatrizPage : ContentPage
    {
        private const string FileName = "MATRIZ.txt";

        public MatrizPage()
        {
            InitializeComponent();
            Loaded += MatrizPage_Loaded; 
        }

        private async void MatrizPage_Loaded(object? sender, EventArgs e)
        {
            // Remover a inscrição para evitar que o evento seja disparado várias vezes
            Loaded -= MatrizPage_Loaded; 
            await LoadAndProcessMatrix();
        }

        private async Task LoadAndProcessMatrix()
        {
            try
            {
                // 1. LER O CONTEÚDO DO ARQUIVO (MauiAsset)
                string fileContent;
                using (Stream fileStream = await FileSystem.OpenAppPackageFileAsync(FileName))
                using (StreamReader reader = new StreamReader(fileStream))
                {
                    fileContent = await reader.ReadToEndAsync();
                }

                if (string.IsNullOrWhiteSpace(fileContent))
                {
                    MatrixDisplayLabel.Text = $"Erro: O arquivo '{FileName}' está vazio.";
                    return;
                }

                // 2. PROCESSAR E MONTAR A NOVA MATRIZ
                string modifiedMatrix = ProcessMatrix(fileContent);

                // 3. EXIBIR O RESULTADO NA TELA
                MatrixDisplayLabel.Text = modifiedMatrix;
            }
            catch (Exception ex)
            {
                // Trata FileNotFoundError e outros erros.
                MatrixDisplayLabel.Text = $"Ocorreu um erro: {ex.Message}. Verifique o arquivo e a Ação de Compilação (MauiAsset).";
            }
        }

        // Esta função aplica a regra Par=" ", Ímpar="#"
        private string ProcessMatrix(string rawMatrixContent)
        {
            StringBuilder sb = new StringBuilder();
            
            // Separa o conteúdo em linhas
            string[] lines = rawMatrixContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                foreach (char numberChar in line)
                {
                    if (int.TryParse(numberChar.ToString(), out int number))
                    {
                        sb.Append(number % 2 == 0 ? "\u00a0" : "#"); 
                    }
                    else
                    {
                        sb.Append("?"); 
                    }
                }
                sb.AppendLine();
            }

            return sb.ToString().TrimEnd();
        }
    }
}