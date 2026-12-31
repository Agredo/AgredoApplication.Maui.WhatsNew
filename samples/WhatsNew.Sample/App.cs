namespace WhatsNew.Sample;

public class App(MainPage page) : Application
{
    protected override Window CreateWindow(IActivationState? activationState) => new(new NavigationPage(page)) { Title = "WhatsNew Sample" };
}
