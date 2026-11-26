using System;
using System.Collections.Generic;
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
    /// Interaction logic for ViewStudents.xaml
    /// </summary>
    public partial class ViewStudents : UserControl
    {
        private readonly StudentService _studentService = new();
        public ViewStudents()
        {
            InitializeComponent();
        }
        private async Task LoadStudentsAsync()
        {
            try
            {
                var students = await _studentService.GetAllStudentsAsync();
                StudentsGrid.ItemsSource = students;
            }
            catch (StudentServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("An unexpected error occurred. Please try again later.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void OpenStudentDetails(Student student)
        {
            StudentDetails detailsWindow = new StudentDetails(student);
            detailsWindow.ShowDialog();
        }
        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadStudentsAsync();
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadStudentsAsync();
        }
        
        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is Student selectedStudent)
            {
                OpenStudentDetails(selectedStudent);
            }
            else
            {
                MessageBox.Show("Please select a student to view details.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
