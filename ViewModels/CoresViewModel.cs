using MauiAndroidApp.Models;
using MauiAndroidApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MauiAndroidApp.ViewModels
{
    public class CoresViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        
        private readonly ColorApiService _colorService = new ColorApiService();
        private readonly List<string> HexSequence = new List<string>
        {
            "#0000FF", "#00FF00", "#FFFFFF", "#FF0000", "#FFA500", "#FFFF00", "#000000"
        };
        private readonly List<(string Cor, string Componente)> InitialData = new List<(string Cor, string Componente)>
        {
            ("MagentaFuchsia", "(vazio)"), ("White", "para"), ("Blue", "Pares"),
            ("Green", "alterar"), ("Black", "#"), ("WebOrange", "e"), ("Yellow", "impares"),
            ("Red", "\" \""), ("Coconut", "Busca"), ("CyanAqua", "primos")
        };
        
        public ObservableCollection<ChaveCor> ListaDeChaves { get; private set; }
        public ObservableCollection<ChaveCor> ListaDeCoresApi { get; private set; } = new ObservableCollection<ChaveCor>();

        private string _fraseFormada = "Processando dados...";
        public string FraseFormada
        {
            get => _fraseFormada;
            set
            {
                if (_fraseFormada != value)
                {
                    _fraseFormada = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public CoresViewModel()
        {
            ListaDeChaves = CarregarItensIniciais();
            LoadApiDataAndFormPhraseAsync();
        }

        private ObservableCollection<ChaveCor> CarregarItensIniciais()
        {
            var lista = new ObservableCollection<ChaveCor>();
            foreach (var item in InitialData)
            {
                lista.Add(new ChaveCor { COR = item.Cor, COMPONENTE = item.Componente });
            }
            return lista;
        }

        private async void LoadApiDataAndFormPhraseAsync()
        {
            int count = HexSequence.Count;

            for (int i = 0; i < count; i++)
            {
                string hex = HexSequence[i];
                
                // 1. Chamada Assíncrona para a API: Obtém o nome da cor real do HEX
                string nomeCorApi = await _colorService.GetColorNameFromHex(hex);
                                
                // Normaliza o nome da cor da API (remove todos os espaços)
                string nomeCorApiNormalizado = nomeCorApi.Replace(" ", string.Empty);

                // 2. BUSCA DO COMPONENTE POR VALOR (Nome da Cor) na ListaDeChaves
                var itemCorrespondente = ListaDeChaves
                    .FirstOrDefault(item => item.COR.Replace(" ", string.Empty) // Normaliza o item da lista
                                               .Equals(nomeCorApiNormalizado, StringComparison.OrdinalIgnoreCase)); // Compara
                
                // O componente será o do item encontrado ou uma string de erro/padrão
                string componenteParaFrase = itemCorrespondente?.COMPONENTE ?? "[Componente Não Mapeado]";
                                
                // 3. Cria e adiciona o item para a LISTA DE CARDS
                ListaDeCoresApi.Add(new ChaveCor
                {
                    HEX = hex,
                    COR = nomeCorApi, 
                    COMPONENTE = componenteParaFrase 
                });
            }
            
            // Construção da Frase 
            var fraseBuilder = new StringBuilder();
            
            foreach (var itemApi in ListaDeCoresApi)
            {
                if (fraseBuilder.Length > 0)
                {
                    fraseBuilder.Append(" ");
                }
                fraseBuilder.Append(itemApi.COMPONENTE); 
            }
            
            FraseFormada = fraseBuilder.ToString().Trim();
        }
    }
}