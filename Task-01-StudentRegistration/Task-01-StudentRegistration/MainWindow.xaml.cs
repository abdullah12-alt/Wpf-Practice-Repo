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

namespace Task_01_StudentRegistration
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

        private void AddStudentButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Add Student",
                Content = new AddStudent(),
                Width = 800,
                Height = 450
            };
            window.ShowDialog();
        }

        private void ViewStudentsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "View Students",
                Content = new ViewStudents(),
                Width = 800,
                Height = 450
            };
            window.ShowDialog();
        }
    }
}