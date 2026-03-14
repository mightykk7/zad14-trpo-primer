using Pract12.classes;
using System;
using System.Collections.Generic;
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
using System.Data;
using Pract12.Service;
using Pract12.Models;
using System.Collections.ObjectModel;

namespace Pract12.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public UserService service { get; set; } = new();
        public User? user { get; set; } = null;
        public ObservableCollection<string> Avatars { get; }
        public MainPage()
        {
            InitializeComponent();
            Avatars = new ObservableCollection<string>
            {
                "C:\\Users\\st310-02\\Desktop\\zad13-trpo-main\\Avatar\\images.png"
            };
            DataContext = this;
        } 

        private void go_form(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StudentFormPage());
        }

        public void Edit(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            NavigationService.Navigate(new StudentFormPage(user));
        }

        private void remove(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(user);
            }
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            NavigationService.Navigate(new StudentFormPage(user));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RolePage());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestGroupPage());
        }
    }
}
