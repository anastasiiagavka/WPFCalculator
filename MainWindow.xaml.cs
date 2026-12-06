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
        /// Обрабатывает нажатие любой цифровой кнопки.
        /// Номер цифры берётся из Content нажатой кнопки.
        /// </summary>
        private void Digit_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string digit = btn.Content.ToString();
            AddDigit(digit);
        }

        /// <summary>
        /// Добавляет цифру в правую часть дисплея
        /// </summary>
        private void AddDigit(string digit)
        {
            if (tbInput.Text == "error" || clearOnNextDigit || tbInput.Text == "0" || equalsPressed)
            {
                tbInput.Text = digit;
                clearOnNextDigit = false;
                equalsPressed = false;
            }
            else
            {
                if (tbInput.Text.Length < 15)
                {
                    tbInput.Text += digit;
                }
            }
        }

        /// <summary>
        /// Ввод запятой
        /// </summary>
        private void btnDot_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error" || clearOnNextDigit || equalsPressed)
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
        /// Обрабатывает нажатие любой операции (+, −, ×, ÷).
        /// Символ берётся из Content и переводится в математический.
        /// </summary>
        private void Operation_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string op = btn.Content.ToString();

            if (op == "−") op = "-";
            else if (op == "×") op = "*";
            else if (op == "÷") op = "/";

            SetOperation(op);
        }

        /// <summary>
        /// Запоминает первое число и операцию, обновляет левую часть дисплея.
        /// </summary>
        private void SetOperation(string operation)
        {
            if (tbInput.Text == "error")
            {
                return;
            }

            // Если операция уже выбрана и второе число ещё не введено, меняем операцию
            if (clearOnNextDigit && currentOperation != "")
            {
                currentOperation = operation;
                tbExpression.Text = op1.ToString() + operation;
                return;
            }

            if (equalsPressed)
            {
                equalsPressed = false;
            }

            op1 = double.Parse(tbInput.Text);
            currentOperation = operation;
            clearOnNextDigit = true;

            tbExpression.Text = op1.ToString() + operation;
            tbInput.Text = "0";
        }

        /// <summary>
        /// Равно
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEquals_Click(object sender, RoutedEventArgs e)
        {
            if (tbInput.Text == "error" || currentOperation == "")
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
        /// Управление
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbInput.Text = "0";
            tbExpression.Text = "";
            op1 = 0;
            currentOperation = "";
            clearOnNextDigit = false;
            equalsPressed = false;
        }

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
        /// Рандом
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRandom_Click(object sender, RoutedEventArgs e)
        {
            int randomNumber = new Random().Next(1, 101);

            if (tbInput.Text == "error" || clearOnNextDigit || equalsPressed || tbInput.Text == "0")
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