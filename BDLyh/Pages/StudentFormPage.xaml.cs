using BDLyh.Models;
using BDLyh.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BDLyh.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentFormPage.xaml
    /// </summary>
    public partial class StudentFormPage : Page, INotifyPropertyChanged
    {
        private StudentService _service = new();
        public Student _student = new();
        public UserProfile _user = new ();
        bool isEdit = false;

        public event PropertyChangedEventHandler? PropertyChanged;

        public StudentFormPage(Student? _editStudent = null)
        {
            InitializeComponent();
            if (_editStudent != null)
            {
                _student = _editStudent;
                isEdit = true;

                if (_student.User == null)
                {
                    _student.User = new UserProfile();
                }
            }
            else
            {
                _student.Birthday = DateTime.Today;
                _student.User = new UserProfile();
            }
            DataContext = _student;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            if (_student.Role == null && _student.RoleId == 0)
            {
                _student.RoleId = 1;
            }
            else if (_student.Role != null && _student.RoleId == 0)
            {
                _student.RoleId = _student.Role.Id;
            }

            if (isEdit)
                _service.Commit();
            else
                _service.Add(_student);
           
            NavigationService.GoBack();
        }
    }
}
