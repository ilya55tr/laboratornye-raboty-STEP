using System.Windows;

namespace exercise4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new List<User>
            {
                new User("Иван", 1500m),
                new User("Анна", 0m),
                new User("Олег", -250m),
                new User("Мария", 800m)
            };
        }
    }
}
