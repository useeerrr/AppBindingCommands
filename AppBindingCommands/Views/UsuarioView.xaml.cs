namespace AppBindingCommands.Views;

using AppBindingCommands.ViewModels;

public partial class UsuarioView : ContentPage
{
	private UsuarioViewModel viewModel;
	public UsuarioView()
	{
		InitializeComponent();
		viewModel = new UsuarioViewModel();
		BindingContext = viewModel;
	}
}