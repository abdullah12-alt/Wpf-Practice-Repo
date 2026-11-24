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
    /// Interaction logic for AddStudent.xaml
    /// </summary>
    public partial class AddStudent : UserControl
    {
        private readonly StudentService _service = new();
        public AddStudent()
        {
            InitializeComponent();
        }
        private void ClearForm()
        {
            FirstNameBox.Text = string.Empty;
            LastNameBox.Text = string.Empty;
            EmailBox.Text = string.Empty;
            PhoneBox.Text = string.Empty;
            DobPicker.SelectedDate = null;
            GenderBox.SelectedIndex = -1;
            CourseBox.Text = string.Empty;
            AddressBox.Text = string.Empty;
        }
        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var student = new Student
            {
                FirstName = FirstNameBox.Text,
                LastName = LastNameBox.Text,
                Email = EmailBox.Text,
                PhoneNumber = PhoneBox.Text,
                DateOfBirth = DobPicker.SelectedDate ?? DateTime.MinValue,
                Gender = (GenderBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty,
                Course = CourseBox.Text,
                Address = AddressBox.Text
            };
            try
            {
                await _service.AddStudentAsync(student);
                MessageBox.Show("Student added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
            }
            catch (StudentServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("An unexpected error occurred while adding the student.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }
    }
}
