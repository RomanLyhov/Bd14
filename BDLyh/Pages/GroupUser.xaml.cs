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
    /// Логика взаимодействия для GroupUser.xaml
    /// </summary>
    public partial class GroupUser : Page, INotifyPropertyChanged
    {
        private InterestGroup _group;
        private UserGroupService _service = new UserGroupService();
        private string _groupTitle;

        public event PropertyChangedEventHandler PropertyChanged;

        public string GroupTitle
        {
            get => _groupTitle;
            set
            {
                if (_groupTitle != value)
                {
                    _groupTitle = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<UserInterestGroup> Members { get; set; }

        public GroupUser(InterestGroup group)
        {
            InitializeComponent();

            _group = group;
            GroupTitle = _group?.Title ?? "Неизвестная группа"; 
            Members = _service.GetGroupMembers(group.Id);

            DataContext = this;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}


