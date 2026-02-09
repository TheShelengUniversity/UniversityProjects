using MemoMe.Views;

namespace MemoMe;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		
		Routing.RegisterRoute(nameof(WelcomePage), typeof(WelcomePage));
		Routing.RegisterRoute(nameof(EditTodoItemPage), typeof(EditTodoItemPage));
	}
}
