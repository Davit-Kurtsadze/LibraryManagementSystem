using System;
using System.Windows.Forms;
using Library.Application.Services;
using Library.Domain.Entities;

namespace LibraryManagementSystem
{
    public partial class Form2 : Form
    {
        // ✅ აქ უნდა იყოს
        private ReaderService _readerService = new ReaderService();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadReaders();
        }

        private void btnAddReader_Click(object sender, EventArgs e)
        {
            try
            {
                var reader = new Reader
                {
                    Id = new Random().Next(1, 10000),

                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    PersonalNumber = txtPersonalNumber.Text,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text
                };

                _readerService.AddReader(reader);

                MessageBox.Show("მკითხველი წარმატებით დაემატა!");

                LoadReaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadReaders()
        {
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = _readerService.GetAll();
        }
    }
}