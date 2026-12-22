namespace NorthPoleClassifier.Core.Models;

public class Child
{
    // Properties
    public int ChildId { get; set; }
    public string Name { get; set; }
    public bool? Status { get; set; } // false = Naughty, true = Nice
    public bool WasReclassified { get; set; }

    // Constructor
    public Child(string name, bool? status = null, bool wasReclassifed = false)
    {

	    this.Name = name;
	    this.Status = status;
	    this.WasReclassified = wasReclassifed;

    }
    
}