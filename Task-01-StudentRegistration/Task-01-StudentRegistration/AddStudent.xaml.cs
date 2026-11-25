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
        private readonly Dictionary<StudentField, (Control Input, TextBlock Error)> _errorTextBlocks;
        public AddStudent()
        {
            InitializeComponent();
            _errorTextBlocks = new()
            {
                [StudentField.FirstName] = (FirstNameBox, FirstNameError),
                [StudentField.LastName] = (LastNameBox, LastNameError),
                [StudentField.Email] = (EmailBox, EmailError),
                [StudentField.PhoneNumber] = (PhoneBox, PhoneError),
                [StudentField.DateOfBirth] = (DobPicker, DobError),
                [StudentField.Gender] = (GenderBox, GenderError),
                [StudentField.Course] = (CourseBox, CourseError),
                [StudentField.Address] = (AddressBox, AddressError)
            };

            foreach (var pair in _errorTextBlocks)
            {
                var field = pair.Key;
                switch (pair.Value.Input) 
                {
                    case TextBox textBox:
                        textBox.TextChanged += (s, e) => ClearFieldError(field);
                        break;
                    case DatePicker datePicker:
                        datePicker.SelectedDateChanged += (s, e) => ClearFieldError(field);
                        break;
                    case ComboBox comboBox:
                        comboBox.SelectionChanged += (s, e) => ClearFieldError(field);
                        break;
                }
            }

        }
        private void ShowStatusMessage(string message, bool isError)
        {
            StatusText.Text = message;
            StatusText.Foreground = isError ? Brushes.Red : Brushes.Green;
            StatusText.Visibility = Visibility.Visible;
            StatusText.BringIntoView();
        }
        private void ClearStatusMessage()
        {
            StatusText.Text = string.Empty;
            StatusText.Visibility = Visibility.Collapsed;
        }
        private void ShowFieldError(StudentField field, string message)
        {
            if (_errorTextBlocks.TryGetValue(field, out var errorTextBlock))
            {
                errorTextBlock.Error.Text = message;
                errorTextBlock.Error.Visibility = Visibility.Visible;
            }
        }
        private void ClearFieldError(StudentField field)
        {
            if (_errorTextBlocks.TryGetValue(field, out var errorTextBlock))
            {
                errorTextBlock.Error.Text = string.Empty;
                errorTextBlock.Error.Visibility = Visibility.Collapsed;
            }
        }
        private void ClearAllFieldErrors()
        {
            foreach (var errorTextBlock in _errorTextBlocks.Values)
            {
                errorTextBlock.Error.Text = string.Empty;
                errorTextBlock.Error.Visibility = Visibility.Collapsed;
            }
        }
        private void ClearForm()
        {
            ClearAllFieldErrors();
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
            ClearAllFieldErrors();
            ClearStatusMessage();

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
                ShowStatusMessage("Student added successfully.", false);
                ClearForm();
            }
            catch (StudentValidationException ex)
            {
                foreach (var error in ex.ValidationErrors)
                {
                    ShowFieldError(error.Field, error.Message);
                }
            }
            catch (StudentServiceException ex)
            {
                ShowStatusMessage(ex.Message, true);
            }
            catch (Exception)
            {
                ShowStatusMessage("An unexpected error occurred while adding the student.", true);
            }
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            ClearStatusMessage();
        }
    }
}
