namespace NorthPoleClassifier.Maui;

public partial class App : Application
{
    private readonly MainPage _mainPage;

    public App(MainPage mainPage)
    {
        InitializeComponent();
        _mainPage = mainPage;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_mainPage)
        {
            Title = "North Pole Naughty & Nice Classifier",
            Width = 960,
            Height = 760
        };

    }
}
