using Pract12.Models;
using Pract12.Service;

using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Pract12.Pages
{
    public partial class GroupMembersPage : Page
    {
        private InterestGroup _group;
        private UserInterestGroupService _membershipService = new();

        public ObservableCollection<UserInterestGroup> GroupMembers { get; set; } = new();
        public UserInterestGroup? SelectedMember { get; set; }
        public string PageTitle => $"Участники группы: {_group.Title}";

        public GroupMembersPage(InterestGroup group)
        {
            InitializeComponent();
            _group = group;
            LoadData();
            DataContext = this;
        }

        private void LoadData()
        {
            try
            {
                var members = _membershipService.GetGroupMembers(_group.Id);
                GroupMembers.Clear();
                foreach (var member in members)
                {
                    GroupMembers.Add(member);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void addMember(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MemberFormPage(_group));
        }

        private void editMember(object sender, RoutedEventArgs e)
        {
            if (SelectedMember != null)
            {
                NavigationService.Navigate(new MemberFormPage(_group, SelectedMember));
            }
            else
            {
                MessageBox.Show("Выберите участника для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void removeMember(object sender, RoutedEventArgs e)
        {
            if (SelectedMember == null)
            {
                MessageBox.Show("Выберите участника для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить участника {SelectedMember.User?.Login} из группы?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _membershipService.Remove(SelectedMember.UserId, SelectedMember.InterestGroupId);
                    LoadData();
                    SelectedMember = null;

                    MessageBox.Show("Участник успешно удален", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}