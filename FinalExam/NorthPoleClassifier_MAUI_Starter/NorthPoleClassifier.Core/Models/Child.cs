namespace NorthPoleClassifier.Core.Models;

public class Child
{
    // Properties
    public int ChildId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool? Status { get; set; } // false = Naughty, true = Nice
    public bool WasReclassified { get; set; }	
    
}