using MauiAndroidApp.Views; // 👈 Adicione este using se a página estiver em Views

namespace MauiAndroidApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		// Registra a rota da home
		 Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));

		// Registra a rota da página inicial 
		Routing.RegisterRoute(nameof(CoresPage), typeof(CoresPage));
        
        // Registra a rota da Seção de Cards
        Routing.RegisterRoute(nameof(CardsApiPage), typeof(CardsApiPage));

        // Registra a rota da Seção da Matriz
        Routing.RegisterRoute(nameof(MatrizPage), typeof(MatrizPage));
	}
}

