using System.Collections.ObjectModel;
using ReviewIT.Modules;

namespace ReviewIT;

public partial class LibraryPage : ContentPage
{
    public LibraryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        
        if (AppData.ListOfQnA != null)
        {
            displayLibrary.ItemsSource = AppData.ListOfQnA;
        }
    }

    private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        
        if (e.CurrentSelection.FirstOrDefault() is Questions selectedQuestion)
        {
           
            await Navigation.PushAsync(new QuestionDetailPage(selectedQuestion));
        }

        
        if (sender is CollectionView collectionView)
        {
            collectionView.SelectedItem = null;
        }
    }

    private async void OnReturn(object sender, EventArgs e)
    {
        
        await Navigation.PopAsync();
    }
}