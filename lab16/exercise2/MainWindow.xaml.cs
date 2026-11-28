using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace exercise2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            SolidColorBrush currentBackground = (SolidColorBrush)button.Background;
            Color color = Color.FromRgb(
                    (byte)Random.Shared.Next(128, 256),
                    (byte)Random.Shared.Next(128, 256),
                    (byte)Random.Shared.Next(128, 256)
            );

            button.Background = new SolidColorBrush(color);
        }
    }
}
