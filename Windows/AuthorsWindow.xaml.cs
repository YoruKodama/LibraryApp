using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Windows
{
    public partial class AuthorsWindow : Window
    {
        public AuthorsWindow()
        {
            InitializeComponent();
            LoadAuthors();

            AuthorsGrid.SelectionChanged += AuthorsGrid_SelectionChanged;
        }

        private void LoadAuthors()
        {
            using var db = new LibraryContext();
            AuthorsGrid.ItemsSource = db.Authors.OrderBy(a => a.LastName).ToList();
        }

        private void AuthorsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is Author author)
            {
                FirstNameBox.Text = author.FirstName;
                LastNameBox.Text = author.LastName;
                BirthDatePicker.SelectedDate = author.BirthDate;
                CountryBox.Text = author.Country;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameBox.Text) || string.IsNullOrWhiteSpace(LastNameBox.Text))
            {
                MessageBox.Show("Введите имя и фамилию автора.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new LibraryContext();
            db.Authors.Add(new Author
            {
                FirstName = FirstNameBox.Text.Trim(),
                LastName = LastNameBox.Text.Trim(),
                BirthDate = BirthDatePicker.SelectedDate,
                Country = CountryBox.Text.Trim()
            });
            db.SaveChanges();

            ClearFields();
            LoadAuthors();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is not Author selected)
            {
                MessageBox.Show("Выберите автора для обновления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new LibraryContext();
            var author = db.Authors.Find(selected.Id);
            if (author == null) return;

            author.FirstName = FirstNameBox.Text.Trim();
            author.LastName = LastNameBox.Text.Trim();
            author.BirthDate = BirthDatePicker.SelectedDate;
            author.Country = CountryBox.Text.Trim();
            db.SaveChanges();

            ClearFields();
            LoadAuthors();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is not Author selected)
            {
                MessageBox.Show("Выберите автора для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить автора \"{selected.FirstName} {selected.LastName}\"?\nВсе книги этого автора тоже будут удалены!",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                using var db = new LibraryContext();
                var author = db.Authors.Find(selected.Id);
                if (author != null)
                {
                    db.Authors.Remove(author);
                    db.SaveChanges();
                }
                ClearFields();
                LoadAuthors();
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e) => ClearFields();

        private void ClearFields()
        {
            FirstNameBox.Text = "";
            LastNameBox.Text = "";
            BirthDatePicker.SelectedDate = null;
            CountryBox.Text = "";
            AuthorsGrid.SelectedItem = null;
        }
    }
}
