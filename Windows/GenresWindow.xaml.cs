using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Windows
{
    public partial class GenresWindow : Window
    {
        public GenresWindow()
        {
            InitializeComponent();
            LoadGenres();

            GenresGrid.SelectionChanged += GenresGrid_SelectionChanged;
        }

        private void LoadGenres()
        {
            using var db = new LibraryContext();
            GenresGrid.ItemsSource = db.Genres.OrderBy(g => g.Name).ToList();
        }

        private void GenresGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GenresGrid.SelectedItem is Genre genre)
            {
                NameBox.Text = genre.Name;
                DescriptionBox.Text = genre.Description;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название жанра.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new LibraryContext();
            db.Genres.Add(new Genre
            {
                Name = NameBox.Text.Trim(),
                Description = DescriptionBox.Text.Trim()
            });
            db.SaveChanges();

            ClearFields();
            LoadGenres();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (GenresGrid.SelectedItem is not Genre selected)
            {
                MessageBox.Show("Выберите жанр для обновления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new LibraryContext();
            var genre = db.Genres.Find(selected.Id);
            if (genre == null) return;

            genre.Name = NameBox.Text.Trim();
            genre.Description = DescriptionBox.Text.Trim();
            db.SaveChanges();

            ClearFields();
            LoadGenres();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GenresGrid.SelectedItem is not Genre selected)
            {
                MessageBox.Show("Выберите жанр для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить жанр \"{selected.Name}\"?\nВсе книги этого жанра тоже будут удалены!",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                using var db = new LibraryContext();
                var genre = db.Genres.Find(selected.Id);
                if (genre != null)
                {
                    db.Genres.Remove(genre);
                    db.SaveChanges();
                }
                ClearFields();
                LoadGenres();
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e) => ClearFields();

        private void ClearFields()
        {
            NameBox.Text = "";
            DescriptionBox.Text = "";
            GenresGrid.SelectedItem = null;
        }
    }
}
