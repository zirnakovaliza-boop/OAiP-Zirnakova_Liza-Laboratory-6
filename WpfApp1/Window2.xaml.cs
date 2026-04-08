using System;
using System.Text;
using System.Windows;

namespace WpfApp1
{
    public partial class Window2 : Window
    {
        int[,] matrix; 
        int rows, cols;
        Random rnd = new Random();

        public Window2()
        {
            InitializeComponent();
        }

        void ShowMatrix()
        {
            if (matrix == null)
            {
                ResultText.Text = "Матрица не создана";
                return;
            }

            MatrixList.Items.Clear();
            for (int i = 0; i < rows; i++)
            {
                string row = "";
                for (int j = 0; j < cols; j++)
                {
                    row += matrix[i, j] + " "; 
                }
                MatrixList.Items.Add(row);
            }
        }

        private void CreateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(RowsBox.Text, out rows))
            {
                ResultText.Text = "Ошибка: введите число строк";
                return;
            }
            if (rows <= 0)
            {
                ResultText.Text = "Строк должно быть больше 0";
                return;
            }

            if (!int.TryParse(ColsBox.Text, out cols))
            {
                ResultText.Text = "Ошибка: введите число столбцов";
                return;
            }
            if (cols <= 0)
            {
                ResultText.Text = "Столбцов должно быть больше 0";
                return;
            }
            matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = 0;

            ShowMatrix();
            ResultText.Text = $"Создана матрица {rows} x {cols}";
        }

        private void RandomBtn_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                ResultText.Text = "Сначала создайте матрицу";
                return;
            }

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = rnd.Next(0, 100); 

            ShowMatrix();
            ResultText.Text = "Матрица заполнена случайно";
        }

        private void EnterBtn_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                ResultText.Text = "Сначала создайте матрицу";
                return;
            }

            string text = InputBox.Text;
            string[] numbers = text.Split(' ');

            if (numbers.Length < rows * cols)
            {
                ResultText.Text = $"Нужно {rows * cols} чисел, а введено {numbers.Length}";
                return;
            }
 

                int index = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (!int.TryParse(numbers[index], out int value))
                    {
                        ResultText.Text = $"Ошибка {numbers[index]} - не число";
                        return;
                    }
                    matrix[i, j] = value;
                    index++;
                }
            }

            ShowMatrix();
            ResultText.Text = "Матрица заполнена";
        }

        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Task3Btn_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                ResultText.Text = "Сначала создайте матрицу";
                return;
            }
            int max = matrix[0, 0];
            int min = matrix[0, 0];
            int rowMax = 0; 
            int rowMin = 0; 

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        rowMax = i;
                    }
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                        rowMin = i;
                    }
                }
            }

            if (rowMax == rowMin)
            {
                ResultText.Text = $"Макс {max} и мин {min} в одной строке";
                return;
            }
            for (int j = 0; j < cols; j++)
            {
                int temp = matrix[rowMax, j];
                matrix[rowMax, j] = matrix[rowMin, j];
                matrix[rowMin, j] = temp;
            }

            ShowMatrix();
            ResultText.Text = $"Строка {rowMax + 1} (макс {max}) и строка {rowMin + 1} (мин {min}) поменялись";
        }
    }
}