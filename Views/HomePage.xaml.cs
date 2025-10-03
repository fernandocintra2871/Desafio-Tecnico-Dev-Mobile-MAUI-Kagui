using MauiAndroidApp.Views;

namespace MauiAndroidApp.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void GoToCoresPage_Clicked(object sender, EventArgs e)
    {
        // Navega para a página de Listagem Inicial
        await Shell.Current.GoToAsync(nameof(CoresPage));
    }

    private async void GoToCardsPage_Clicked(object sender, EventArgs e)
    {
        // Navega para a página de Cards
        await Shell.Current.GoToAsync(nameof(CardsApiPage));
    }

    private async void GoToMatrizPage_Clicked(object sender, EventArgs e)
    {
        // Navega para a página da Matriz
        await Shell.Current.GoToAsync(nameof(MatrizPage));
    }
}