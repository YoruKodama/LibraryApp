using System;
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Windows
{
    public partial class BookEditWindow : Window
    {
        private readonly int? _bookId;

        public BookEditWindow(int? bookId = null)
        {
            InitializeComponent();
            _bookId = bookId;
            Title = bookId == null ? "Добавить книгу" : "Редактировать книгу";
            LoadComboBoxes();

            if (bookId != null)
                LoadBook(bookId.Value);
        }

        private void LoadComboBoxes()
        {
            using var db = new LibraryContext();

            var authors = db.Authors.OrderBy(a => a.LastName).ToList();
            AuthorBox.ItemsSource = authors;
            AuthorBox.DisplayMemberPath = "LastName";

            var genres = db.Genres.OrderBy(g => g.Name).ToList();
            GenreBox.ItemsSource = genres;
            GenreBox.DisplayMemberPath = "Name";
        }

        private void LoadBook(int id)
        {
            using var db = new LibraryContext();
            var book = db.Books.Find(id);
            if (book == null) return;

            TitleBox.Text = book.Title;
            YearBox.Text = book.PublishYear.ToString();
            IsbnBox.Text = book.ISBN;
            QuantityBox.Text = book.QuantityInStock.ToString();

            // Выбрать автора и жанр в комбобоксах
            for (int i = 0; i < AuthorBox.Items.Count; i++)
            {
                if (((Author)AuthorBox.Items[i]).Id == book.AuthorId)
                {
                    AuthorBox.SelectedIndex = i;
                    break;
                }
            }
            for (int i = 0; i < GenreBox.Items.Count; i++)
            {
                if (((Genre)GenreBox.Items[i]).Id == book.GenreId)
                {
                    GenreBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите название книги.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (AuthorBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите автора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (GenreBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите жанр.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(YearBox.Text, out int year) || year < 0 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Введите корректный год издания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(QuantityBox.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Введите корректное количество (>= 0).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new LibraryContext();

            Book book;
            if (_bookId == null)
            {
                book = new Book();
                db.Books.Add(book);
            }
            else
            {
                book = db.Books.Find(_bookId.Value)!;
            }

            book.Title = TitleBox.Text.Trim();
            book.AuthorId = ((Author)AuthorBox.SelectedItem).Id;
            book.GenreId = ((Genre)GenreBox.SelectedItem).Id;
            book.PublishYear = year;
            book.ISBN = IsbnBox.Text.Trim();
            book.QuantityInStock = qty;

            db.SaveChanges();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
