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

using Pract12.Service;
using Pract12.Models;

namespace Pract12.Pages
{
    public partial class InterestGroupPage : Page
    {
        public InterestGroupService service { get; set; } = new();
        public InterestGroup? current { get; set; } = null;

        public InterestGroupPage()
        {
            InitializeComponent();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestGroupForm());
        }

        private void edit(object sender, RoutedEventArgs e)
        {
            if (current != null)
            {
                NavigationService.Navigate(new InterestGroupForm(current));
            }
            else
            {
                MessageBox.Show("Выберите группу для редактирования",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void remove(object sender, RoutedEventArgs e)
        {
            if (current != null)
            {
                if (MessageBox.Show($"Вы действительно хотите удалить группу '{current.Title}'?",
                    "Удалить группу?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    service.Remove(current);
                }
            }
            else
            {
                MessageBox.Show("Выберите группу для удаления", "Выберите группу",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void viewMembers(object sender, RoutedEventArgs e)
        {
            if (current != null)
            {
                NavigationService.Navigate(new GroupMembersPage(current));
            }
            else
            {
                MessageBox.Show("Выберите группу для просмотра участников",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}