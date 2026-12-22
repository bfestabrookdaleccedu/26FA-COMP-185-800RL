namespace NorthPoleClassifier.Maui;

public partial class MainPage : ContentPage
{
    private NorthPoleDbContext _db; 
    private List<Child> children = new();

    public MainPage()
    {
        
        InitializeComponent();
        // Connect to SQLite database
        _db = new NorthPoleDbContext();
        children = _db.Children.ToList();
        // TODO: Load at least 10 children (static list first, then EF Core + SQLite)
        List<Child> Children = new List<Child>{
            new Child() { Name = "Maya" },
            new Child() { Name = "Tom" },
            new Child() { Name = "Ben" },
            new Child() { Name = "Mike" },
            new Child() { Name = "Jasmine" },
            new Child() { Name = "John" },
            new Child() { Name = "Matt" },
            new Child() { Name = "Messi" },
            new Child() { Name = "Rummenigge" },
            new Child() { Name = "Tony" };
        };
        _db.Children.AddRange(Child);
        _db.SaveChanges();

        //refresh list
        children = _db.Children.ToList();
    }

    // TODO: Add a button click handler that calls ClassificationService and updates the UI
    public void ClassificationService_Clicked(object sender, EventArgs e){
        Message.Show("Merry Christmas!!!!");
        ClassificationService.CheckListTwice();
    }
    public void UpdateTheUI_Clicked(object sender, EventArgs e){
        
    
    }
}
