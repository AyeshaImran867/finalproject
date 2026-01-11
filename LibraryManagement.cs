using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace finalproject
{
    public partial class LibraryManagement : Form
    {
        // Book class
        class Book
        {
            public int BookId { get; set; }
            public string BookName { get; set; }
            public string Author { get; set; }
            public string Status { get; set; } // Issued / Available
        }

        // Book list (no database)
        List<Book> books = new List<Book>();

        public LibraryManagement()
        {
            InitializeComponent();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            Book b = new Book();
            b.BookId = int.Parse(txtBookId.Text);
            b.BookName = txtBookName.Text;
            b.Author = txtAuthor.Text;
            b.Status = "Available";

            books.Add(b);
            RefreshGrid();
            ClearFields();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtBookId.Text);
            Book book = books.FirstOrDefault(x => x.BookId == id);

            if (book != null)
            {
                books.Remove(book);
                RefreshGrid();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Book not found");
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtBookId.Text);
            Book book = books.FirstOrDefault(x => x.BookId == id);

            if (book != null && book.Status == "Available")
            {
                book.Status = "Issued";
                MessageBox.Show("Book Issued");
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Book not available");
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtBookId.Text);
            Book book = books.FirstOrDefault(x => x.BookId == id);

            if (book != null && book.Status == "Issued")
            {
                book.Status = "Available";
                MessageBox.Show("Book Returned");
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Book not issued");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.ToLower();
            var result = books
                .Where(x => x.BookName.ToLower().Contains(search))
                .ToList();

            dataGridView1.DataSource = result;
        }

        // REFRESH GRID
        void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = books;
        }

        // CLEAR INPUT FIELDS
        void ClearFields()
        {
            txtBookId.Clear();
            txtBookName.Clear();
            txtAuthor.Clear();
        }


    }
}
