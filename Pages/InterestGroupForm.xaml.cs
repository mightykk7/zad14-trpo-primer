using Pract12.Models;
using Pract12.Service;

using System;
using System.Windows;
using System.Windows.Controls;

namespace Pract12.Pages
{
    public partial class InterestGroupForm : Page
    {
        private InterestGroup _currentGroup;
        private InterestGroupService _service = new();
        private bool _isEdit = false;

        public string PageTitle => _isEdit ? "Редактирование группы" : "Новая группа";

        public InterestGroupForm(InterestGroup? group = null)
        {
            InitializeComponent();

            if (group == null)
            {
                _currentGroup = new InterestGroup();
                _isEdit = false;
            }
            else
            {
                _currentGroup = group;
                _isEdit = true;
                // Заполняем поля при редактировании
                TitleTextBox.Text = _currentGroup.Title;
                DescriptionTextBox.Text = _currentGroup.Description;
            }
        }

        private void save(object sender, RoutedEventArgs e)
        {
            // Проверяем, что название не пустое
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название группы", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Заполняем данные из полей ввода
                _currentGroup.Title = TitleTextBox.Text.Trim();
                _currentGroup.Description = DescriptionTextBox.Text.Trim();

                if (_isEdit)
                {
                    _service.Update(_currentGroup);
                    MessageBox.Show("Группа успешно обновлена", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _service.Add(_currentGroup);
                    MessageBox.Show("Группа успешно создана", "Успех",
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