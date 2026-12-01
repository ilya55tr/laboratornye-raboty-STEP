using System.IO;
using System.Windows;

namespace lab19
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                DirectoriesListBox.ItemsSource = Directory.GetDirectories(@"C:\");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Не удалось получить список каталогов");
            }
        }
    }
}
