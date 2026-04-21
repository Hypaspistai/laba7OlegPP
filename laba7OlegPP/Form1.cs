using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba7OlegPP
{
    public partial class Form1 : Form
    {
        private Book myBook;
        public Form1()
        {
            InitializeComponent();
            myBook = new Book();
        }

        private void Название_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox4.Clear();
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                myBook.title = textBox1.Text;
            }
            else
            {
                myBook.title = "Неизвестно";
            }
            myBook.author = string.IsNullOrWhiteSpace(textBox2.Text) ? "Щегольков Олег" : textBox2.Text;
            if (int.TryParse(textBox3.Text, out int yearValue))
            {
                myBook.year = yearValue;
            }
            else
            {
                myBook.year = 1992;
            }
            myBook.DisplayInfo();
            textBox4.AppendText($"Название: {myBook.title}, Автор: {myBook.author}, Год: {myBook.year}\r\n\r\n");
            textBox4.AppendText("---------------------------------------\r\n");
            textBox4.AppendText($"Название (title): {myBook.title}\r\n");
            textBox4.AppendText($"Автор (author): {myBook.author}\r\n");
            textBox4.AppendText($"Год (year): {myBook.year}\r\n");
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
