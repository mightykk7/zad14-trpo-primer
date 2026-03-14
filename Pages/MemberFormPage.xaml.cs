using Pract12.Models;
using Pract12.Service;

using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Pract12.Pages
{
    public partial class MemberFormPage : Page
    {
        private InterestGroup _group;
        private UserInterestGroup? _existingMember;
        private UserService _userService = new();
        private UserInterestGroupService _membershipService = new();
        private bool _isEdit = false;

        public string Title => _isEdit ? "Редактирование участника" : "Добавление участника";
        public bool ShowUserInfo => SelectedUser != null;

        public ObservableCollection<User> AvailableUsers { get; set; } = new();
        public User? SelectedUser { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.Now;
        public bool IsModerator { get; set; } = false;

        public MemberFormPage(InterestGroup group, UserInterestGroup? member = null)
        {
            InitializeComponent();
            _group = group;

            if (member != null)
            {
                _existingMember = member;
                _isEdit = true;
                SelectedUser = member.User;
                JoinedAt = member.JoinedAt;
                IsModerator = member.IsModerator;
            }

            LoadData();
            DataContext = this;
        }

        private void LoadData()
        {
            try
            {
                var allUsers = _userService.Users;
                var currentMembers = _membershipService.GetGroupMembers(_group.Id);

                AvailableUsers.Clear();

                if (_isEdit)
                {
                    // При редактировании показываем только текущего пользователя
                    if (_existingMember?.User != null)
                    {
                        AvailableUsers.Add(_existingMember.User);
                    }
                }
                else
                {
                    // При добавлении показываем всех пользователей, кроме уже состоящих в группе
                    foreach (var user in allUsers)
                    {
                        bool isMember = currentMembers.Any(m => m.UserId == user.Id);
                        if (!isMember)
                        {
                            AvailableUsers.Add(user);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_isEdit)
                {
                    // Обновление существующего участника
                    if (_existingMember != null)
                    {
                        _existingMember.JoinedAt = JoinedAt;
                        _existingMember.IsModerator = IsModerator;
                        _membershipService.Update(_existingMember);
                        MessageBox.Show("Участник успешно обновлен", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    // Добавление нового участника
                    var newMember = new UserInterestGroup
                    {
                        UserId = SelectedUser.Id,
                        InterestGroupId = _group.Id,
                        JoinedAt = JoinedAt,
                        IsModerator = IsModerator
                    };

                    _membershipService.Add(newMember);
                    MessageBox.Show("Участник успешно добавлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                back(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}