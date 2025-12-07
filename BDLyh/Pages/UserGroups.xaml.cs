using BDLyh.Models;
using BDLyh.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для UserGroups.xaml
    /// </summary>
    public partial class UserGroups : Page, INotifyPropertyChanged
    {
        public UserGroupService service { get; set; } = new();
        private UserInterestGroup _selectedUserGroup;
        private ObservableCollection<UserInterestGroup> _userGroups = new ObservableCollection<UserInterestGroup>();

        public UserInterestGroup selectedUserGroup
        {
            get => _selectedUserGroup;
            set
            {
                if (_selectedUserGroup != value)
                {
                    _selectedUserGroup = value;
                    OnPropertyChanged();
                    UpdateUserGroups();
                }
            }
        }

        public ObservableCollection<UserInterestGroup> UserGroupsList
        {
            get => _userGroups;
            set
            {
                _userGroups = value;
                OnPropertyChanged();
            }
        }

        public UserGroups()
        {
            InitializeComponent();
            DataContext = this;
        }
        private void UpdateUserGroups()
        {
            if (selectedUserGroup != null && selectedUserGroup.User != null)
            {
                UserGroupsList = new ObservableCollection<UserInterestGroup>(
                    service.GetUserGroups(selectedUserGroup.UserId));
            }
            else
            {
                UserGroupsList.Clear();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        public void Edit(object sender, EventArgs e)
        {
            if (selectedUserGroup == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            NavigationService.Navigate(new StudentFormPage(selectedUserGroup.User.Student));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
