namespace CyberSafeEdu.Views;

[QueryProperty(nameof(Score), "Score")]
[QueryProperty(nameof(Total), "Total")]
public partial class ResultPage : ContentPage
{
    private int _score;
    private int _total;

    public int Score
    {
        get => _score;
        set
        {
            _score = value;
            UpdateView();
        }
    }

    public int Total
    {
        get => _total;
        set
        {
            _total = value;
            UpdateView();
        }
    }

    public ResultPage()
    {
        InitializeComponent();
    }

    private void UpdateView()
    {
        if (Total <= 0)
            return;

        ScoreLabel.Text = $"Tu puntaje: {Score} / {Total}";

        double ratio = (double)Score / Total;

        if (ratio <= 0.33)
        {
            LevelLabel.Text = "Nivel de seguridad: Bajo";
            AdviceLabel.Text =
                "Necesitas reforzar tus conocimientos de seguridad digital.\n\n" +
                "Recomendaciones:\n" +
                "• Revisa con detalle las secciones de contraseñas, phishing y redes sociales.\n" +
                "• Evita compartir contraseñas y nunca las envíes por correo.\n" +
                "• Ante dudas, consulta con soporte de la universidad antes de entregar datos.";
        }
        else if (ratio <= 0.66)
        {
            LevelLabel.Text = "Nivel de seguridad: Medio";
            AdviceLabel.Text =
                "Tienes buenas bases, pero aún puedes mejorar.\n\n" +
                "Recomendaciones:\n" +
                "• Revisa tus contraseñas y asegúrate de que sean largas y únicas.\n" +
                "• Presta más atención a los detalles de los correos sospechosos.\n" +
                "• Ajusta la privacidad de tus redes sociales.";
        }
        else
        {
            LevelLabel.Text = "Nivel de seguridad: Alto";
            AdviceLabel.Text =
                "Demuestras un buen nivel de conciencia digital.\n\n" +
                "Recomendaciones:\n" +
                "• Mantén tus buenas prácticas y actualiza tus contraseñas periódicamente.\n" +
                "• Ayuda a otros estudiantes a identificar correos de phishing.\n" +
                "• Sigue atento a nuevas amenazas y recomendaciones de seguridad.";
        }
    }

    private async void OnBackToQuizClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}