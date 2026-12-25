using Library.Application.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library.Domain.Entities;

namespace LibraryManagementSystem
{
    public partial class Form1 : Form
    {
        private static BookService _bookService = new BookService();
        private int selectedBookId = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var book = new Book
                {
                    Id = new Random().Next(1, 10000),
                    Title = txtTitle.Text,
                    ISBN = txtISBN.Text,
                    Author = txtAuthor.Text,
                    Category = txtCategory.Text,
                    Year = int.Parse(txtYear.Text),
                    TotalQuantity = int.Parse(txtTotal.Text),
                    AvailableQuantity = int.Parse(txtAvailable.Text)
                };

                _bookService.AddBook(book);

                MessageBox.Show("წიგნი წარმატებით დაემატა");

                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadBooks()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _bookService.GetAllBooks();
        }

        // თუ textBox4_TextChanged error გაქვს და არ გჭირდება:
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows.Count == 0)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedBookId = Convert.ToInt32(row.Cells[0].Value);

            txtTitle.Text = row.Cells[1].Value.ToString();
            txtISBN.Text = row.Cells[2].Value.ToString();
            txtAuthor.Text = row.Cells[3].Value.ToString();
            txtCategory.Text = row.Cells[4].Value.ToString();
            txtYear.Text = row.Cells[5].Value.ToString();
            txtTotal.Text = row.Cells[6].Value.ToString();
            txtAvailable.Text = row.Cells[7].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                var updatedBook = new Book
                {
                    Id = selectedBookId,
                    Title = txtTitle.Text,
                    ISBN = txtISBN.Text,
                    Author = txtAuthor.Text,
                    Category = txtCategory.Text,
                    Year = int.Parse(txtYear.Text),
                    TotalQuantity = int.Parse(txtTotal.Text),
                    AvailableQuantity = int.Parse(txtAvailable.Text)
                };

                _bookService.UpdateBook(updatedBook);

                MessageBox.Show("წიგნი განახლდა!");

                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedBookId == 0)
                {
                    MessageBox.Show("აირჩიე წიგნი");
                    return;
                }

                _bookService.DeleteBook(selectedBookId);

                MessageBox.Show("წიგნი წაიშალა!");

                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReaders_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
