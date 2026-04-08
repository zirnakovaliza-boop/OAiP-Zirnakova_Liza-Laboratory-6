using System;
using System.Windows;

namespace WpfApp1
{
    public partial class Window5 : Window
    {
        public Window5()
        {
            InitializeComponent();
        }

        public class ProductCalories
        {
            public int CaloriesPer100g { get; set; }  
            public double WeightInGrams { get; set; } 
            public double CalculateTotalCalories()
            {
                try
                {
                    checked  
                    {
                        return (CaloriesPer100g * WeightInGrams) / 100.0;
                    }
                }
                catch (OverflowException)
                {
                    throw new OverflowException("Слишком большое значение калорийности");
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ProductCalories product = new ProductCalories();

                if (!int.TryParse(InputTextBox.Text.Trim(), out int calories) || calories <= 0)
                {
                    Result.Text = "Ошибка! Введите корректную калорийность (целое положительное число)";
                    return;
                }
                if (calories > 1000)
                {
                    Result.Text = "Предупреждение! Слишком высокая калорийность (более 1000 ккал/100г)";
                }

                product.CaloriesPer100g = calories;

                string weightInput = WeightTextBox.Text.Trim().Replace('.', ','); 

                if (!double.TryParse(weightInput, out double weight) || weight <= 0)
                {
                    Result.Text = "Ошибка! Введите корректный вес (положительное число)";
                    return;
                }

                if (weight > 100000) 
                {
                    Result.Text = "Ошибка! Вес не может превышать 100 кг";
                    return;
                }

                product.WeightInGrams = weight;

                double result = product.CalculateTotalCalories();

                if (result > 1000000)
                {
                    Result.Text = $"Общая калорийность: {result:F0} ккал ({(result / 1000):F2} тыс. ккал)";
                }
                else
                {
                    Result.Text = $"Общая калорийность: {result:F1} ккал";
                }
            }
            catch (OverflowException ex)
            {
                Result.Text = $"Ошибка переполнения: {ex.Message}";
            }
            catch (Exception ex)
            {
                Result.Text = $"Неожиданная ошибка: {ex.Message}";
            }
        }

        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
