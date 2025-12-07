using BDLyh.Models;
using BDLyh.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для RolUs.xaml
    /// </summary>
    public partial class RolUs : Page, INotifyPropertyChanged
    {
        Role _role = new();
        RoleService serv = new();
        bool IsEdit = false;

        public event PropertyChangedEventHandler? PropertyChanged;

        public RolUs(Role? role=null)
        {
            InitializeComponent();
            if (role != null)
            {
                _role = role;
                IsEdit = true;
                serv.LoadRelation(role, "Students");
            }
            DataContext = _role;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (IsEdit)
                serv.Commit();
            else
                serv.Add(_role);
            back(sender, e);
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
