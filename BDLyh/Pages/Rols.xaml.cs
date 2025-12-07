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
    /// Логика взаимодействия для Rols.xaml
    /// </summary>
    public partial class Rols : Page, INotifyPropertyChanged
    {
        public RoleService roleService { get; set; }=new ();
        public Role role { get; set; } = null;

        public Rols()
        {
            InitializeComponent();
            roleService = new RoleService();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RolUs());
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void remove(object sender, RoutedEventArgs e)
        {
            if (role != null)
            {
                if (MessageBox.Show("Вы действительно хотите удалить группу?",
                "Удалить группу?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    roleService.Remove(role);
                }
            }
            else
            {
                MessageBox.Show("Выберите группу для удаления", "Выберите группу",
                MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void edit(object sender, RoutedEventArgs e)
        {
            if (role != null)
            {
                NavigationService.Navigate(new RolUs(role));
            }
            else
            {
                MessageBox.Show("Выберите группу");
            }
        }
    }
}
