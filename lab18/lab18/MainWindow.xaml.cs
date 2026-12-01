using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab18
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            Button button = (Button)sender;
            double maxX = Math.Max(0, Canvas.ActualWidth - button.ActualWidth);
            double maxY = Math.Max(0, Canvas.ActualHeight - button.ActualHeight);

            Duration duration = TimeSpan.FromMilliseconds(200);

            DoubleAnimation animationHorizontal = new DoubleAnimation(Random.Shared.NextDouble() * maxX, duration);
            button.BeginAnimation(Canvas.LeftProperty, animationHorizontal);

            DoubleAnimation animationVertical = new DoubleAnimation(Random.Shared.NextDouble() * maxY, duration);
            button.BeginAnimation(Canvas.TopProperty, animationVertical);
        }
    }
}