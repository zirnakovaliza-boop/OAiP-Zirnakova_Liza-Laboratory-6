using System;
using System.Text;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        int[,] matrix; 
        int rows, cols;
        Random rnd = new Random();
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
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
                StringBuilder row = new StringBuilder();
                for (int j = 0; j < cols; j++)
                {
                    row.Append(matrix[i, j].ToString().PadLeft(4));
                }
                MatrixList.Items.Add(row.ToString());
            }
        }

        private void CreateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(RowsBox.Text, out rows) || rows <= 0) 
            {
                {
                    ResultText.Text = "Ошибка: Введите целое число строк! Размер должен быть больше 0";
                    return;
                }
            }

            if (!int.TryParse(ColsBox.Text, out cols) || cols <= 0)
            {
                ResultText.Text = "Ошибка: Введите целое число столбцов! Размер должен быть больше 0";
                return;
            }

            matrix = new int[rows, cols];
            ShowMatrix();
            ResultText.Text = $"Создана матрица {rows} x {cols}";
        }
        private void RandomBtn_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                ResultText.Text = "Сначала создайте матрицу!";
                return;
            }

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = rnd.Next(-10, 11);

            ShowMatrix();
            ResultText.Text = "Сгенерировано от -10 до 10";
        }

        private void EnterBtn_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                ResultText.Text = "Сначала создайте матрицу!";
                return;
            }

            string text = InputBox.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                ResultText.Text = "Введите числа!";
                return;
            }

            string[] parts = text.Split(new char[] { ' ', '\n', '\r', '\t', ',' },
                                       StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < rows * cols)
            {
                ResultText.Text = $"Ошибка: нужно {rows * cols} чисел, введено {parts.Length}";
                return;
            }

            int index = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (!int.TryParse(parts[index], out int value))
                    {
                        ResultText.Text = $"Ошибка: '{parts[index]}' - не число!";
                        return;
                    }
                    matrix[i, j] = value;
                    index++;
                }
            }

            ShowMatrix();
            ResultText.Text = $"Матрица {rows} x {cols} заполнена";
        }

        private void TransposedBtn_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                ResultText.Text = "Сначала создайте матрицу!";
                return;
            }

            int newRows = cols;
            int newCols = rows; int[,] transposed = new int[newRows, newCols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    transposed[j, i] = matrix[i, j];
                }
            }
            matrix = transposed;
            rows = newRows;
            cols = newCols;
            ShowMatrix();
            ResultText.Text = $"Матрица транспонирована: {rows} x {cols}";
        }
    }
}