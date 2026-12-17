using CarCustomChecker.Services;

namespace CarCustomChecker
{
	public partial class App : Application
	{
		public App()
		{
			InitializeComponent();

			DependencyService.Register<DataService>();
		}

		protected override Window CreateWindow(IActivationState? activationState) => new(new AppShell());
	}
}
