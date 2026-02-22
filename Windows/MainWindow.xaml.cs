using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Windows
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadFilters();
            LoadBooks();
        }

        // ---------- Вспомогательный класс для ComboBox фильтра авторов ----------
        private class AuthorItem
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
        }

        // ---------- Загрузка фильтров ----------
        private void LoadFilters()
        {
            using var db = new LibraryContext();

            var authors = db.Authors
                .OrderBy(a => a.LastName)
                .Select(a => new AuthorItem { Id = a.Id, FullName = a.FirstName + " " + a.LastName })
                .ToList();
            authors.Insert(0, new AuthorItem { Id = 0, FullName = "Все авторы" });
            AuthorFilter.ItemsSource = authors;
            AuthorFilter.SelectedIndex = 0;

            var genres = db.Genres.OrderBy(g => g.Name).ToList();
            genres.Insert(0, new Genre { Id = 0, Name = "Все жанры" });
            GenreFilter.ItemsSource = genres;
            GenreFilter.SelectedIndex = 0;
        }

        // ---------- Загрузка книг с фильтрацией ----------
        private void LoadBooks()
        {
            using var db = new LibraryContext();

            var query = db.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            // Поиск по названию
            var search = SearchBox?.Text?.Trim();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(b => b.Title.ToLower().Contains(search.ToLower()));

            // Фильтр по автору
            if (AuthorFilter?.SelectedItem is AuthorItem authorItem && authorItem.Id != 0)
                query = query.Where(b => b.AuthorId == authorItem.Id);

            // Фильтр по жанру
            if (GenreFilter?.SelectedItem is Genre genreItem && genreItem.Id != 0)
                query = query.Where(b => b.GenreId == genreItem.Id);

            var books = query
                .OrderBy(b => b.Title)
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    Author = b.Author.FirstName + " " + b.Author.LastName,
                    Genre = b.Genre.Name,
                    b.PublishYear,
                    b.ISBN,
                    b.QuantityInStock
                })
                .ToList();

            BooksGrid.ItemsSource = books;
        }

        // ---------- События фильтрации ----------
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => LoadBooks();
        private void Filter_Changed(object sender, SelectionChangedEventArgs e) => LoadBooks();

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            AuthorFilter.SelectedIndex = 0;
            GenreFilter.SelectedIndex = 0;
            LoadBooks();
        }

        // ---------- Добавить книгу ----------
        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var window = new BookEditWindow();
            if (window.ShowDialog() == true)
            {
                LoadFilters();
                LoadBooks();
            }
        }

        // ---------- Редактировать книгу ----------
        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите книгу для редактирования.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dynamic selected = BooksGrid.SelectedItem;
            int bookId = (int)selected.Id;

            var window = new BookEditWindow(bookId);
            if (window.ShowDialog() == true)
            {
                LoadFilters();
                LoadBooks();
            }
        }

        // ---------- Удалить книгу ----------
        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите книгу для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить эту книгу?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                dynamic selected = BooksGrid.SelectedItem;
                int bookId = (int)selected.Id;

                using var db = new LibraryContext();
                var book = db.Books.Find(bookId);
                if (book != null)
                {
                    db.Books.Remove(book);
                    db.SaveChanges();
                }
                LoadBooks();
            }
        }

        // ---------- Управление авторами ----------
        private void ManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorsWindow();
            window.ShowDialog();
            LoadFilters();
            LoadBooks();
        }

        // ---------- Управление жанрами ----------
        private void ManageGenres_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenresWindow();
            window.ShowDialog();
            LoadFilters();
            LoadBooks();
        }
    }
}
