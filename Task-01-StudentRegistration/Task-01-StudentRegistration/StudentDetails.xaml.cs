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
using System.Windows.Shapes;

namespace Task_01_StudentRegistration
{
    /// <summary>
    /// Interaction logic for StudentDetails.xaml
    /// </summary>
    public partial class StudentDetails : Window
    {
        public StudentDetails(Student student)
        {
            InitializeComponent();
            IdText.Text = student.Id.ToString();
            NameText.Text = student.FullName;
            EmailText.Text = student.Email;
            PhoneText.Text = student.PhoneNumber;
            DobText.Text = student.DateOfBirth.ToString("dd/MM/yyyy");
            GenderText.Text = student.Gender.ToString();
            CourseText.Text = student.Course;
            AddressText.Text = student.Address;
        }
    }
}
