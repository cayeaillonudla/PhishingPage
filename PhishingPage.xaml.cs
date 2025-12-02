namespace CyberSafeEdu.Views;

public partial class PhishingPage : ContentPage
{
    public PhishingPage()
    {
        InitializeComponent();
    }

    private async void OnSafeClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Análisis",
            "En realidad, este correo es sospechoso. Utiliza un correo no institucional, genera presión con tiempo límite y pide tus credenciales a través de un enlace no oficial.",
            "OK");
    }

    private async void OnPhishingClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Correcto",
            "Bien identificado. Este es un ejemplo típico de phishing: remitente extraño, lenguaje urgente, amenaza de bloqueo y enlace no oficial donde piden tus credenciales.",
            "OK");
    }
}
