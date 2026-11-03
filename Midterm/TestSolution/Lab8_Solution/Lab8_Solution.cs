SimpleToDoList.razor
HTML
@page "/"

<h1>To-Do List</h1>

<div class="new-item-container">
  <input type="text" @bind="NewItemTitle" placeholder="Enter a new to-do item" />
  <button @onclick="AddToDoItem">Add Task</button>
</div>

<ul class="todo-list">
  @foreach (var item in ToDoItems)
  {
    <li>
      <input type="checkbox" @bind="item.IsCompleted" />
      <span class="todo-text">@item.Title</span>
    </li>
  }
</ul>

@code {
  private string NewItemTitle { get; set; } = "";
  private List<ToDoItem> ToDoItems = new List<ToDoItem>();

  private void AddToDoItem()
  {
    if (string.IsNullOrEmpty(NewItemTitle))
    {
      return; // Prevent adding empty items
    }

    ToDoItems.Add(new ToDoItem { Title = NewItemTitle, IsCompleted = false });
    NewItemTitle = ""; // Clear input field for next entry
  }
}

.new-item-container {
  display: flex;
  margin-bottom: 10px;
}

.new-item-container button {
  margin-left: 10px;
}

.todo-list {
  list-style: none;
  padding: 0;
}

.todo-list li {
  display: flex;
  align-items: center;
  padding: 5px;
  border-bottom: 1px solid #ddd;
}

.todo-text {
  flex-grow: 1;
}


Explanation:
This code defines a Blazor component named ToDoList.razor.
It creates a ToDoItem class with properties for Title and IsCompleted.
The component utilizes a List<ToDoItem> named ToDoItems to store the to-do items, representing the application state.
A string variable NewItemTitle is used to hold the user's input for the new to-do item.
Data binding is implemented using @bind directives to connect user input and the component's variables.
The AddToDoItem method is triggered when the "Add Task" button is clicked. It adds a new ToDoItem object with the entered title to the ToDoItems list and clears the input field.
The @foreach loop iterates through the ToDoItems list and displays each item's title within the to-do list.
Checkboxes are included for each item, bound to the IsCompleted property, allowing users to mark tasks as completed.
Basic CSS styling is added for improved visual presentation.
