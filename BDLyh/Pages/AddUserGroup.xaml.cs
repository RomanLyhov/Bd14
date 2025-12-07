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
    /// Логика взаимодействия для AddUserGroup.xaml
    /// </summary>
    public partial class AddUserGroup : Page, INotifyPropertyChanged
    {
        private UserGroupService _userGroupService = new UserGroupService();
        private StudentService _studentService = new StudentService();
        private InterestGroupService _groupService = new InterestGroupService();
        private Student _preSelectedStudent;

        public event PropertyChangedEventHandler? PropertyChanged;

        public AddUserGroup(Student student)
        {
            InitializeComponent();
            _preSelectedStudent = student;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();

            if (_preSelectedStudent != null)
            {
                UsersComboBox.SelectedItem = _preSelectedStudent;
            }
        }


        private void LoadData()
        {
            try
            {
                UsersComboBox.ItemsSource = _studentService.Students;
                GroupsComboBox.ItemsSource = _groupService.InterestGroups;
                DatePicker.SelectedDate = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя!", "Ошибка");
                UsersComboBox.Focus();
                return;
            }

            if (GroupsComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу!", "Ошибка");
                GroupsComboBox.Focus();
                return;
            }

            if (DatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату вступления!", "Ошибка");
                DatePicker.Focus();
                return;
            }

            var selectedUser = UsersComboBox.SelectedItem as Student;
            var selectedGroup = GroupsComboBox.SelectedItem as InterestGroup;

            if (selectedUser == null || selectedGroup == null)
            {
                MessageBox.Show("Выберите пользователя и группу!", "Ошибка");
                return;
            }

            try
            {
                var membership = new UserInterestGroup
                {
                    UserId = selectedUser.Id,
                    InterestGroupId = selectedGroup.Id,
                    JoinedAt = DatePicker.SelectedDate.Value,
                    IsModerator = ModeratorCheckBox.IsChecked ?? false
                };

                _userGroupService.Add(membership);

                MessageBox.Show("Пользователь добавлен в группу!", "Успех");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}


