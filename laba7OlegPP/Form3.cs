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
    public struct Point
    {
        // Публичные поля
        public int X;
        public int Y;

        // Конструктор для удобства
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        // Метод перемещения точки
        public void Move(int deltaX, int deltaY)
        {
            X += deltaX;
            Y += deltaY;
        }

        // Метод вывода координат
        public string PrintCoordinates()
        {
            return $"Точка: ({X}, {Y})";
        }
    }
    public partial class Form3 : Form
    {
        // Объявляем две точки
        private Point p1; // Будет создана через new
        private Point p2; // Будет создана без new
        public Form3()
        {
            InitializeComponent();
            // Инициализация точек
            // Способ 1: С использованием оператора new
            p1 = new Point();

            // Способ 2: Без использования new (просто объявили переменную)
            // Значения полей нужно будет установить вручную перед использованием
            p2 = new Point(); // Временно создаем через new, но покажем и ручную инициализацию

            // Устанавливаем начальные значения в полях ввода
            textBox1.Text = "0"; // X для точки 1
            textBox2.Text = "0"; // Y для точки 1
            textBox3.Text = "0"; // X для точки 2
            textBox4.Text = "0"; // Y для точки 2
            textBox5.Text = "";  // Поле для вывода результата
            textBox5.ReadOnly = true; // Делаем поле только для чтения
            textBox5.Multiline = true; // Для удобного вывода
            textBox5.Height = 100; // Увеличиваем высоту
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем координаты для точки 1 из полей ввода
                int x1 = Convert.ToInt32(textBox1.Text);
                int y1 = Convert.ToInt32(textBox2.Text);

                // Получаем координаты для точки 2 из полей ввода
                int x2 = Convert.ToInt32(textBox3.Text);
                int y2 = Convert.ToInt32(textBox4.Text);

                // ДЕМОНСТРАЦИЯ РАЗНЫХ СПОСОБОВ СОЗДАНИЯ СТРУКТУРЫ

                // Способ 1: С использованием оператора new
                p1 = new Point(x1, y1);

                // Способ 2: Без использования new (ручная инициализация полей)
                p2.X = x2;
                p2.Y = y2;

                // Очищаем поле вывода
                textBox5.Clear();

                // Выводим начальные координаты
                textBox5.AppendText("=== НАЧАЛЬНЫЕ КООРДИНАТЫ ===\r\n");
                textBox5.AppendText($"{p1.PrintCoordinates()} (создана через new)\r\n");
                textBox5.AppendText($"{p2.PrintCoordinates()} (создана без new)\r\n");

                // Демонстрируем работу метода Move для точки 1
                textBox5.AppendText("\r\n=== ПЕРЕМЕЩЕНИЕ ТОЧКИ 1 ===\r\n");
                textBox5.AppendText("Перемещаем точку 1 на (5, -3)\r\n");
                p1.Move(5, -3);
                textBox5.AppendText($"Новые координаты: {p1.PrintCoordinates()}\r\n");

                // Дополнительная демонстрация: перемещение точки 2
                textBox5.AppendText("\r\n=== ПЕРЕМЕЩЕНИЕ ТОЧКИ 2 ===\r\n");
                textBox5.AppendText("Перемещаем точку 2 на (-2, 7)\r\n");
                p2.Move(-2, 7);
                textBox5.AppendText($"Новые координаты: {p2.PrintCoordinates()}\r\n");

                // Итоговая информация о структурах
                textBox5.AppendText("\r\n=== ИНФОРМАЦИЯ О СТРУКТУРАХ ===\r\n");
                textBox5.AppendText("Структуры являются значимыми типами (value types)\r\n");
                textBox5.AppendText("• При создании через new поля автоматически инициализируются нулями\r\n");
                textBox5.AppendText("• При создании без new поля нужно инициализировать вручную\r\n");
                textBox5.AppendText("• Структуры можно создавать без оператора new\r\n");

                // Обновляем поля ввода с новыми значениями (опционально)
                textBox1.Text = p1.X.ToString();
                textBox2.Text = p1.Y.ToString();
                textBox3.Text = p2.X.ToString();
                textBox4.Text = p2.Y.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите целые числа для координат X и Y!",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";
            textBox5.Clear();

            // Сбрасываем точки
            p1 = new Point(0, 0);
            p2 = new Point(0, 0);

            MessageBox.Show("Координаты сброшены!", "Сброс",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
