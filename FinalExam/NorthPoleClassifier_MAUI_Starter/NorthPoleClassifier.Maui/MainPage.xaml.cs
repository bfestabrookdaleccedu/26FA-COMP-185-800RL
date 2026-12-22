namespace NorthPoleClassifier.Maui;

public partial class MainPage : ContentPage
{
    private NorthPoleDbContext _db; 
    private List<Child> children = new();
  public static list<children> kid {get;} = new List<string>
    public MainPage()
    {
        
        InitializeComponent();
        // Connect to SQLite database
        _db = new GarageContext();
        children = _db.Child.ToList();
        // TODO: Load at least 10 children (static list first, then EF Core + SQLite)
    }

    // TODO: Add a button click handler that calls ClassificationService and updates the UI
    public void ClassificationService_Clicked(object sender, EventArgs e){
        
    }
    public void UpdateTheUI_Clicked(object sender, EventArgs e){
        
    }
}
