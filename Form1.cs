using System;
using System.Windows.Forms;

namespace laba4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            try
            {

                double x0 = double.Parse(textBoxX0.Text);
                double xk = double.Parse(textBoxXk.Text);
                double dx = double.Parse(textBoxDx.Text);
                double a = double.Parse(textBoxA.Text);
                double b = double.Parse(textBoxB.Text);

                if (dx <= 0)
                {
                    MessageBox.Show("Ошибка! Шаг табулирования должен быть больше нуля.",
                                    "Некорректный параметр", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (x0 > xk)
                {
                    MessageBox.Show("Ошибка! Начальное значение не может быть больше конечного.",
                                    "Некорректный диапазон", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int pointsCount = (int)Math.Ceiling((xk - x0) / dx) + 1;

                textBoxResult.Clear();

                textBoxResult.Text += "╔══════════════════════════════════════════════════════════════════╗" + Environment.NewLine;
                textBoxResult.Text += "║                    ТАБУЛИРОВАНИЕ ФУНКЦИИ                         ║" + Environment.NewLine;
                textBoxResult.Text += "╠══════════════════════════════════════════════════════════════════╣" + Environment.NewLine;
                textBoxResult.Text += "║  y = 0,1 · a · x³ · tg(a - b·x)                                  ║" + Environment.NewLine;
                textBoxResult.Text += "╚══════════════════════════════════════════════════════════════════╝" + Environment.NewLine;
                textBoxResult.Text += Environment.NewLine;
                textBoxResult.Text += "┌──────┬──────────────┬───────────────────────┐" + Environment.NewLine;
                textBoxResult.Text += "│  №   │      x       │          y            │" + Environment.NewLine;
                textBoxResult.Text += "├──────┼──────────────┼───────────────────────┤" + Environment.NewLine;

                int counter = 0;
                for (double currentX = x0; currentX <= xk + dx / 2; currentX += dx)
                {
                    counter++;

                    double currentY = 0.1 * a * Math.Pow(currentX, 3) * Math.Tan(a - b * currentX);
                    textBoxResult.Text += string.Format("│{0,5} │{1,12:F4} │{2,22:F8}│",
                                                         counter, currentX, currentY) + Environment.NewLine;
                }

                textBoxResult.Text += "└──────┴──────────────┴───────────────────────┘" + Environment.NewLine;
                textBoxResult.Text += Environment.NewLine;
                textBoxResult.Text += "╔══════════════════════════════════════════════════════════════════╗" + Environment.NewLine;
                textBoxResult.Text += string.Format("║  ИТОГО ВЫЧИСЛЕНО ТОЧЕК: {0,35} ║", counter) + Environment.NewLine;
                textBoxResult.Text += "╚══════════════════════════════════════════════════════════════════╝" + Environment.NewLine;
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка формата данных!\n\nУбедитесь, что все поля заполнены корректно.\nИспользуйте запятую для разделения дробной части.",
                                "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Ошибка! Возникло деление на ноль.\n\nПроверьте, что знаменатель не обращается в ноль.",
                                "Математическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}\n\nПроверьте правильность введенных данных.",
                                "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxX0.Text = "-0,5";
            textBoxXk.Text = "2,5";
            textBoxDx.Text = "0,05";
            textBoxA.Text = "10,2";
            textBoxB.Text = "1,25";

            textBoxResult.Clear();
            textBoxResult.Text = "✓ Программа готова к работе.\n";
            textBoxResult.Text += "✓ Введите параметры табулирования или оставьте значения по умолчанию.\n";
            textBoxResult.Text += "✓ Нажмите кнопку 'Вычислить' для построения таблицы.\n";
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxResult.Clear();
            textBoxResult.Text = "Результаты очищены. Нажмите 'Вычислить' для нового расчета.";
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            textBoxX0.Text = "-0,5";
            textBoxXk.Text = "2,5";
            textBoxDx.Text = "0,05";
            textBoxA.Text = "10,2";
            textBoxB.Text = "1,25";
            textBoxResult.Clear();
            textBoxResult.Text = "Параметры сброшены к значениям по умолчанию.";
        }
    }
}