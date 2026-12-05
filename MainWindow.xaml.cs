using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFCalculator
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Сложение
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            double op1, op2, result;
            if(!double.TryParse(this.tbFirst.Text,out op1))
            {
                MessageBox.Show("Первый операнд не является числом", "Проверка ввода",MessageBoxButton.OK, MessageBoxImage.Error);
                tbFirst.Clear();
                tbFirst.Focus();
                return;
            }
            if (!double.TryParse(this.tbSecond.Text, out op2))
            {
                MessageBox.Show("Второй операнд не является числом", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tbSecond.Clear();
                tbSecond.Focus();
                return;
            }
            result=op1+op2;
            tbResult.Text = "Ответ: " + result;
        }
        /// <summary>
        /// Разность
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSub_Click(object sender, RoutedEventArgs e)
        {
            double op1, op2, result;
            if (!double.TryParse(this.tbFirst.Text, out op1))
            {
                MessageBox.Show("Первый операнд не является числом", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tbFirst.Clear();
                tbFirst.Focus();
                return;
            }
            if (!double.TryParse(this.tbSecond.Text, out op2))
            {
                MessageBox.Show("Второй операнд не является числом", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tbSecond.Clear();
                tbSecond.Focus();
                return;
            }
            result = op1 - op2;
            tbResult.Text = "Ответ: " + result;
        }
        /// <summary>
        /// Умножение
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnMul_Click(object sender, RoutedEventArgs e)
        {
            double op1, op2, result;
            if (!double.TryParse(this.tbFirst.Text, out op1))
            {
                MessageBox.Show("Первый операнд не является числом", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tbFirst.Clear();
                tbFirst.Focus();
                return;
            }
            if (!double.TryParse(this.tbSecond.Text, out op2))
            {
                MessageBox.Show("Второй операнд не является числом", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tbSecond.Clear();
                tbSecond.Focus();
                return;
            }
            result = op1 * op2;
            tbResult.Text = "Ответ: " + result;
        }
        /// <summary>
        /// Деление
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDiv_Click(object sender, RoutedEventArgs e)
        {
            double op1, op2, result;
            if (!double.TryParse(this.tbFirst.Text, out op1))
            {
                MessageBox.Show("Первый операнд не является числом", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tbFirst.Clear();
                tbFirst.Focus();
                return;
            }
            if (!double.TryParse(this.tbSecond.Text, out op2))
            {
                MessageBox.Show("Второй операнд не является числом", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tbSecond.Clear();
                tbSecond.Focus();
                return;
            }
            if(op2 == 0)
            {
                MessageBox.Show("Нельзя делить на 0", "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                tbSecond.Clear();
                tbSecond.Focus();
                return;
            }
            result = op1 / op2;
            tbResult.Text = "Ответ: " + result;
        }
    }
}
