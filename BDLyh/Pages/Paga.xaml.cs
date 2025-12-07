using BDLyh.Models;
using BDLyh.Pages;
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

namespace BDLyh
{
    /// <summary>
    /// Логика взаимодействия для Paga.xaml
    /// </summary>
    public partial class Paga : Page, INotifyPropertyChanged
    {
        public StudentService service { get; set; } = new();
        private Student _student;
        private ObservableCollection<UserInterestGroup> _selectedGroups = new ObservableCollection<UserInterestGroup>();

        public Student student
        {
            get => _student;
            set
            {
                if (_student != value)
                {
                    _student = value;
                    OnPropertyChanged();
                    UpdateSelectedGroups();
                }
            }
        }

        public ObservableCollection<UserInterestGroup> SelectedGroups
        {
            get => _selectedGroups;
            set
            {
                _selectedGroups = value;
                OnPropertyChanged();
            }
        }

        public Paga()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void go_form(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StudentFormPage());
        }

        public void Edit(object sender, EventArgs e)
        {
            if (student == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            NavigationService.Navigate(new StudentFormPage(student));
        }

        private void UpdateSelectedGroups()
        {
            if (student != null && student.User != null && student.User.UserInterestGroups != null)
            {
                SelectedGroups = new ObservableCollection<UserInterestGroup>(student.User.UserInterestGroups);
            }
            else
            {
                SelectedGroups.Clear();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (student == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(student);
                student = null;
            }
        }

        private void go_group(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestedGroup());
        }

        private void go_addgroup(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUserGroup(student));
        }

        private void AddUserToGroup_Click(object sender, RoutedEventArgs e)
        {
            if (student == null)
            {
                MessageBox.Show("Сначала выберите пользователя!", "Внимание");
                return;
            }

            NavigationService.Navigate(new AddUserGroup(student));
        }

        private void EditGroup(object sender, EventArgs e)
        {
            var listView = sender as ListView;
            if (listView?.SelectedItem is UserInterestGroup selectedGroup)
            {
                MessageBox.Show($"Выбрана группа: {selectedGroup.InterestGroup?.Title}", "Информация");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void go_rols(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Rols());
        }
    }
}


