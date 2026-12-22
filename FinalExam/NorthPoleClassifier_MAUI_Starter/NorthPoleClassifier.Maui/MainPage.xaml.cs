using Microsoft.EntityFrameworkCore;
using NorthPoleClassifier.Core.Data;
using NorthPoleClassifier.Core.Models;
using NorthPoleClassifier.Core.Services;

namespace NorthPoleClassifier.Maui;

public partial class MainPage : ContentPage
{
    private readonly NorthPoleDbContext _db;

    public MainPage()
    {
        InitializeComponent();
        _db = new NorthPoleDbContext();
        RefreshLists();
    }

    private async void OnCheckListClicked(object sender, EventArgs e)
    {
        if (!ClassificationService.TryCheckListTwice(out string? errorMessage))
        {
            await DisplayAlert("Classification Error", errorMessage ?? "The child list could not be classified.", "OK");
            return;
        }

        RefreshLists();
    }

    private void RefreshLists()
    {
        List<Child> children = _db.Children.AsNoTracking().ToList();

        NaughtyView.ItemsSource = children.Where(child => child.Status == false).ToList();
        NiceView.ItemsSource = children.Where(child => child.Status == true).ToList();

        NaughtyCountLabel.Text = $"Total Naughty: {children.Count(child => child.Status == false)}";
        NiceCountLabel.Text = $"Total Nice: {children.Count(child => child.Status == true)}";
        ReclassifiedCountLabel.Text = $"Total Reclassified: {children.Count(child => child.WasReclassified)}";
    }
}
