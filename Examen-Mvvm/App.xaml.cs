using Examen_Mvvm_AliciaPBarahona.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Examen_Mvvm_AliciaPBarahona;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPAge = new MainPage();
	}

}