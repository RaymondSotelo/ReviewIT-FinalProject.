using ReviewIT.Modules;

namespace ReviewIT;

public partial class QuestionDetailPage : ContentPage
{
    
    private Questions _currentQuestion;

    public QuestionDetailPage(Questions selectedQuestion)
    {
        InitializeComponent();

        // Store the question passed from the LibraryPage
        _currentQuestion = selectedQuestion;

        // E display the question data
        lblQuestion.Text = _currentQuestion.question;
        lblAnswer.Text = _currentQuestion.answer;
    }

    private void OnRevealClicked(object sender, EventArgs e)
    {
       
        answerFrame.IsVisible = true;
        btnReveal.IsVisible = false;
    }

    

    private void OnEditClicked(object sender, EventArgs e)
    {
        // 1. Hide the View Labels, Show the Edit Entries
        lblQuestion.IsVisible = false;
        editQuestion.IsVisible = true;
        editQuestion.Text = lblQuestion.Text;

        lblAnswer.IsVisible = false;
        editAnswer.IsVisible = true;
        editAnswer.Text = lblAnswer.Text;

        // 2. Ensure the answer frame is visible so the user can see what they are editing
        answerFrame.IsVisible = true;
        btnReveal.IsVisible = false;

        // 3. Swap Edit button for Save button
        btnEdit.IsVisible = false;
        btnSave.IsVisible = true;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Validation: Don't allow empty questions/answers
        if (string.IsNullOrWhiteSpace(editQuestion.Text) || string.IsNullOrWhiteSpace(editAnswer.Text))
        {
            await DisplayAlert("Error", "Fields cannot be empty", "OK");
            return;
        }

        // 1. Update the actual data object
        _currentQuestion.question = editQuestion.Text;
        _currentQuestion.answer = editAnswer.Text;

        // 2. Update the Display Labels
        lblQuestion.Text = _currentQuestion.question;
        lblAnswer.Text = _currentQuestion.answer;

        // 3. Switch back to View Mode
        lblQuestion.IsVisible = true;
        editQuestion.IsVisible = false;
        lblAnswer.IsVisible = true;
        editAnswer.IsVisible = false;

        // 4. Swap buttons back
        btnEdit.IsVisible = true;
        btnSave.IsVisible = false;

        await DisplayAlert("Success", "Question updated successfully!", "OK");
    }

    // ---DElete ---

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Delete", "Are you sure you want to delete this question?", "Yes", "No");

        if (confirm)
        {
            
            AppData.ListOfQnA.Remove(_currentQuestion);

            await DisplayAlert("Success", "Question has been deleted.", "OK");

            // Go back to the Library page
            await Navigation.PopAsync();
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}