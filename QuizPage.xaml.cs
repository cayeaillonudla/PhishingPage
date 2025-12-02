using System.Collections.Generic;

namespace CyberSafeEdu.Views;

public partial class QuizPage : ContentPage
{
    public QuizPage()
    {
        InitializeComponent();
    }

    private async void OnCalculateResultClicked(object sender, EventArgs e)
    {
        int score = 0;
        int total = 3;

        // Respuestas correctas:
        // P1 -> Q1Option1
        // P2 -> Q2Option3
        // P3 -> Q3Option2

        if (Q1Option1.IsChecked)
            score++;

        if (Q2Option3.IsChecked)
            score++;

        if (Q3Option2.IsChecked)
            score++;

        var parameters = new Dictionary<string, object>
        {
            { "Score", score },
            { "Total", total }
        };

        await Shell.Current.GoToAsync(nameof(ResultPage), parameters);
    }
}
