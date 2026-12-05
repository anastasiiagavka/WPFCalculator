using System;
using System.Windows;
using System.Windows.Controls;

namespace WPFCalculator
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double op1 = 0;
        private string currentOperation = "";
        private bool clearOnNextDigit = false;
        private bool equalsPressed = false;

        public MainWindow()
        {
            InitializeComponent();
            tbInput.Text = "0";
            tbExpression.Text = "";
        }

        /// <summary>
        /// Ввод цифры 0
        /// </summary>
        private void btn0_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "0";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "0";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "0";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 1
        /// </summary>
        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "1";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "1";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "1";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 2
        /// </summary>
        private void btn2_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "2";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "2";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "2";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 3
        /// </summary>
        private void btn3_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "3";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "3";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "3";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 4
        /// </summary>
        private void btn4_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "4";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "4";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "4";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 5
        /// </summary>
        private void btn5_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "5";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "5";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "5";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 6
        /// </summary>
        private void btn6_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "6";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "6";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "6";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 7
        /// </summary>
        private void btn7_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "7";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "7";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "7";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 8
        /// </summary>
        private void btn8_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "8";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "8";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "8";
                }
            }
        }

        /// <summary>
        /// Ввод цифры 9
        /// </summary>
        private void btn9_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "9";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }
            if (clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = "9";
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += "9";
                }
            }
        }

        /// <summary>
        /// Ввод запятой
        /// </summary>
        private void btnDot_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "0,";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }

            if (clearOnNextDigit || equalsPressed)
            {
                tbInput.Text = "0,";
                clearOnNextDigit = false;
                equalsPressed = false;
                return;
            }

            if (!tbInput.Text.Contains(","))
            {
                tbInput.Text += ",";
            }
        }

        /// <summary>
        /// Сложение
        /// </summary>
        private void btnAdd_Click_1(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                return;
            }

            if (clearOnNextDigit && currentOperation != "")
            {
                currentOperation = "+";
                tbExpression.Text = op1.ToString() + "+";
                return;
            }

            if (equalsPressed)
            {
                equalsPressed = false;
            }

            op1 = double.Parse(tbInput.Text);
            currentOperation = "+";
            clearOnNextDigit = true;

            tbExpression.Text = op1.ToString() + "+";

            tbInput.Text = "0";
        }

        /// <summary>
        /// Разность
        /// </summary>
        private void btnSub_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                return;
            }

            if (clearOnNextDigit && currentOperation != "")
            {
                currentOperation = "-";
                tbExpression.Text = op1.ToString() + "-";
                return;
            }

            if (equalsPressed)
            {
                equalsPressed = false;
            }

            op1 = double.Parse(tbInput.Text);
            currentOperation = "-";
            clearOnNextDigit = true;

            tbExpression.Text = op1.ToString() + "-";
            tbInput.Text = "0";
        }

        /// <summary>
        /// Умножение
        /// </summary>
        private void btnMul_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                return;
            }

            if (clearOnNextDigit && currentOperation != "")
            {
                currentOperation = "*";
                tbExpression.Text = op1.ToString() + "*";
                return;
            }

            if (equalsPressed)
            {
                equalsPressed = false;
            }

            op1 = double.Parse(tbInput.Text);
            currentOperation = "*";
            clearOnNextDigit = true;

            tbExpression.Text = op1.ToString() + "*";
            tbInput.Text = "0";
        }

        /// <summary>
        /// Деление
        /// </summary>
        private void btnDiv_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                return;
            }

            if (clearOnNextDigit && currentOperation != "")
            {
                currentOperation = "/";
                tbExpression.Text = op1.ToString() + "/";
                return;
            }

            if (equalsPressed)
            {
                equalsPressed = false;
            }

            op1 = double.Parse(tbInput.Text);
            currentOperation = "/";
            clearOnNextDigit = true;

            tbExpression.Text = op1.ToString() + "/";
            tbInput.Text = "0";
        }

        /// <summary>
        /// Равно — вычисление результата
        /// </summary>
        private void btnEquals_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                return;
            }

            if (currentOperation == "")
            {
                return;
            }

            double op2 = double.Parse(tbInput.Text);
            double result = 0;

            if (currentOperation == "+")
            {
                result = op1 + op2;
            }
            else if (currentOperation == "-")
            {
                result = op1 - op2;
            }
            else if (currentOperation == "*")
            {
                result = op1 * op2;
            }
            else if (currentOperation == "/")
            {
                if (op2 == 0)
                {
                    tbInput.Text = "error";
                    tbExpression.Text = "";
                    MessageBox.Show("На ноль делить нельзя", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    currentOperation = "";
                    clearOnNextDigit = false;
                    equalsPressed = true;
                    return;
                }
                result = op1 / op2;
            }

            tbExpression.Text = "";
            tbInput.Text = result.ToString();
            currentOperation = "";
            clearOnNextDigit = true;
            equalsPressed = true;
        }

        /// <summary>
        /// Очистка "C"
        /// </summary>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbInput.Text = "0";
            tbExpression.Text = "";
            op1 = 0;
            currentOperation = "";
            clearOnNextDigit = false;
            equalsPressed = false;
        }

        /// <summary>
        /// Удаление последнего символа "←"
        /// </summary>
        private void btnBackspace_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "0";
                equalsPressed = false;
                return;
            }

            if (clearOnNextDigit || equalsPressed)
            {
                return;
            }

            if (tbInput.Text.Length > 1)
            {
                tbInput.Text = tbInput.Text.Substring(0, tbInput.Text.Length - 1);
            }
            else
            {
                tbInput.Text = "0";
            }
        }

        /// <summary>
        /// Смена знака "+/-"
        /// </summary>
        private void btnSign_Click(object sender, RoutedEventArgs e)
        {
            double value;

            if (tbInput.Text == "error")
            {
                return;
            }

            if (double.TryParse(tbInput.Text, out value))
            {
                value = -value;
                tbInput.Text = value.ToString();
            }
        }

        /// <summary>
        /// Генерация случайного числа от 1 до 100
        /// </summary>
        private void btnRandom_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error")
            {
                tbInput.Text = "0";
                clearOnNextDigit = false;
                equalsPressed = false;
            }

            Random rnd = new Random();
            int randomNumber = rnd.Next(1, 101); // от 1 до 100

            if (clearOnNextDigit || equalsPressed || tbInput.Text == "0")
            {
                tbInput.Text = randomNumber.ToString();
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                tbInput.Text = randomNumber.ToString();
            }
        }
    }
}