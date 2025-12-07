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
    /// Логика взаимодействия для InterestedGroup.xaml
    /// </summary>
    public partial class InterestedGroup : Page, INotifyPropertyChanged
    {
        public InterestGroupService Service { get; set; } = new();
        public InterestGroup? CurrentGroup { get; set; } = null;
        public Student? CurrentStudent { get; set; }

        public InterestedGroup()
        {
            InitializeComponent();
            DataContext = this;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestedAdd());
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (CurrentGroup != null)
            {
                if (MessageBox.Show("Вы действительно хотите удалить группу?",
                    "Удалить группу?",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Service.Remove(CurrentGroup);
                }
            }
            else
            {
                MessageBox.Show("Выберите группу для удаления",
                    "Выберите группу",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Edit_Click(object sender, MouseButtonEventArgs e)
        {
            if (CurrentGroup != null)
            {
                NavigationService.Navigate(new InterestedAdd(CurrentGroup));
            }
            else
            {
                MessageBox.Show("Выберите группу для редактирования");
            }
        }

        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentGroup != null)
            {
                NavigationService.Navigate(new AddUserGroup(CurrentStudent));
            }
            else
            {
                MessageBox.Show("Выберите группу для добавления участника!");
            }
        }

        private void ucha_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentGroup != null)
            {
                NavigationService.Navigate(new GroupUser(CurrentGroup));
            }
            else
            {
                MessageBox.Show("Выберите группу!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
