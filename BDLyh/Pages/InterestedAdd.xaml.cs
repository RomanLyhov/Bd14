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
    /// Логика взаимодействия для InterestedAdd.xaml
    /// </summary>
    public partial class InterestedAdd : Page, INotifyPropertyChanged
    {
        private InterestGroup _group = new InterestGroup();
        private InterestGroupService _service = new InterestGroupService();
        bool IsEdit = false;

        public event PropertyChangedEventHandler? PropertyChanged;

        public InterestedAdd(InterestGroup? group = null)
        {
            InitializeComponent();
            if (group != null)
            {
                _group = group;
                IsEdit = true;
            }
            DataContext = _group;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_group.Title))
            {
                MessageBox.Show("Введите название группы!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsEdit)
            {
                _service.Commit();
                MessageBox.Show("Группа успешно обновлена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                _service.Add(_group);
                MessageBox.Show("Группа успешно добавлена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }

            NavigationService.GoBack();
        }
    }
}
