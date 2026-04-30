using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Diagnostics;

namespace wizualne_lab7.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_OnClick(object? sender, RoutedEventArgs e)
        {
            // Fahrenheit = Celsius * (9/5) + 32;
            if(double.TryParse(Celsius.Text, out double C))
            {
                var F = C * (9.0 / 5.0) + 32;
                Fahrenheit.Text = F.ToString();
            }
            else
            {
                Celsius.Text = "0";
                Fahrenheit.Text = "0";
            }

        }
    }
}