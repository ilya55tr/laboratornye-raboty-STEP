using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SelfWork
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Client client = new Client();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = client;
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (client.FullName == "" ||
                client.PassportSeries == "" ||
                client.PassportNumber == "" || 
                !client.PassportNumber.All(char.IsDigit)||
                !client.PassportSeries.All(char.IsDigit))
            {
                MessageBox.Show("Заполните все поля или \nпроверьте корректность введенных данных\n(Серия или номер)", 
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            ClientInfoWindow infoWindow= new ClientInfoWindow();
            infoWindow.DataContext = this.DataContext;
            infoWindow.ShowDialog();
        }
    }
}