using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba7OlegPP
{
    public class BankAccount
    {
        public string accountNumber;
        public double balance;

        public BankAccount(string accountNumber)
        {
            this.accountNumber = accountNumber;
            this.balance = 0;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
            }
        }

        public double GetBalance()
        {
            return balance;
        }

        public void SetBalance(double amount)
        {
            if (amount >= 0)
            {
                balance = amount;
            }
        }
    }
    public partial class Банк : Form
    {
        private BankAccount account;
        public Банк()
        {

            InitializeComponent();
            // Создаем счет при запуске
            account = new BankAccount("12345");
            // Устанавливаем начальные значения полей
            textBox1.Text = "0";
            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";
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

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем значения из полей ввода
                double initialBalance = Convert.ToDouble(textBox1.Text);
                double depositAmount = Convert.ToDouble(textBox2.Text);
                double withdrawAmount = Convert.ToDouble(textBox3.Text);

                // Логика расчета
                if (initialBalance >= 0)
                {
                    account.SetBalance(initialBalance);
                }

                if (depositAmount > 0)
                {
                    account.Deposit(depositAmount);
                }

                if (withdrawAmount > 0)
                {
                    if (withdrawAmount <= account.GetBalance())
                    {
                        account.Withdraw(withdrawAmount);
                    }
                    else
                    {
                        MessageBox.Show("Недостаточно средств для снятия!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                // Выводим текущий баланс
                double currentBalance = account.GetBalance();
                textBox4.Text = currentBalance.ToString();

                // Формируем сообщение для пользователя
                string message = $"Начальный баланс: {initialBalance}\n";
                message += $"Пополнение: {depositAmount}\n";
                message += $"Снятие: {withdrawAmount}\n";
                message += $"───────────────\n";
                message += $"Текущий баланс: {currentBalance}";

                MessageBox.Show(message, "Результат операции",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числа во все поля!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
