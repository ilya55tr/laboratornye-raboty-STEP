using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace exercise2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ChooseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog();
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }
            try
            {
                DirectoryInfo folder = new DirectoryInfo(dialog.FolderName);
                FolderInfoTextBlock.Text = $"Название каталога: {folder.Name}\n" +
                    $"Полное название каталога: {folder.FullName}\n" +
                    $"Время создания каталога: {folder.CreationTime}";

                long size = folder.EnumerateFiles("*", SearchOption.AllDirectories).Sum(file => file.Length);
                FolderSizeTextBlock.Text = $"Размер папки: {size} байт";
            }
            catch (Exception ex)
            {
                FolderSizeTextBlock.Text = $"Не удалось прочитать каталог: {ex.Message}";
            }
        }
    }
}
