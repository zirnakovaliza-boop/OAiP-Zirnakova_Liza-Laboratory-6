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

namespace WpfApp1
{
    public partial class Window4 : Window
    {
        public Window4()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string input = InputTextBox.Text.Trim();
            string[] numberString = input.Split(' ');

            if (numberString.Length < 2)
            {
                Result.Text = "Ошибка! Введите минимум 2 числа";
                return;
            }
            double[] numbers = new double[numberString.Length];

            for (int i = 0; i < numberString.Length; i++)
            {
                string currentNumber = numberString[i].Replace('.', ',');
                if (!double.TryParse(currentNumber, out numbers[i]))
                {
                    Result.Text = $"Ошибка! '{numberString[i]}' не является числом";
                    return;
                }
            }
            Result.Text = "В массиве нет одинаковых чисел, стоящих рядом";

            for (int i = 0; i < numbers.Length - 1; i++)
            {
                if (numbers[i] == numbers[i + 1])
                {
                    Result.Text = "В массиве есть одинаковые числа";
                    return;
                }
            }
        }

        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}