using System;
using System.Windows;

namespace WpfApp1
{
    public partial class Window3 : Window
    {
        public Window3()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string input = InputTextBox.Text.Trim();
            string[] ticketDigits = input.Split(' ');

            if (ticketDigits.Length != 4)
            {
                Result.Text = "Ошибка! Введите 4 числа через пробел";
                return;
            }

            foreach (string digit in ticketDigits)
            {
                if (!long.TryParse(digit, out _))
                {
                    Result.Text = "Ошибка! Введите только целые, положительные числа";
                    return;
                }
            }

            if (ticketDigits[0] == ticketDigits[3] && ticketDigits[1] == ticketDigits[2])
            {
                Result.Text = "Номер билета зеркальный";
            }
            else
            {
                Result.Text = "Номер билета не зеркальный";
            }
        }

        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}