using System;
using System.Windows;

namespace WpfApp1
{
    public partial class Window1 : Window
    {
        private int countEnglish = 0;
        private int countGerman = 0;
        private int countFrench = 0;
        private int countNone = 0;
        private int totalStudents = 0;
        private int currentStudent = 0;

        public Window1()
        {
            InitializeComponent();
            StartNewSurvey();
        }
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(Students.Text, out int number) && number > 0)
            {
                totalStudents = number;
                currentStudent = 0;

                countEnglish = 0;
                countGerman = 0;
                countFrench = 0;
                countNone = 0;
                Result.Text = $"Начинаем опрос. Всего студентов: {totalStudents}";
                Prompt.Text = $"Студент №{currentStudent + 1}: Введите код языка";
                InputBox.Text = "";
                ResultButton.IsEnabled = true;
            }
            else
            {
                Result.Text = "Ошибка! Введите целое положительное число";
            }
        }

        private void ResultButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentStudent >= totalStudents)
            {
                Result.Text = "Опрос уже завершен. Начните новый опрос.";
                return;
            }

            if (int.TryParse(InputBox.Text, out int choice))
            {
                if (choice >= 0 && choice <= 3)
                {
                    switch (choice)
                    {
                        case 1:
                            countEnglish++;
                            Result.Text = "Записал: Английский";
                            break;
                        case 2:
                            countGerman++;
                            Result.Text = "Записал: Немецкий";
                            break;
                        case 3:
                            countFrench++;
                            Result.Text = "Записал: Французский";
                            break;
                        case 0:
                            countNone++;
                            Result.Text = "Записал: Не изучал";
                            break;
                    }
                    currentStudent++;
                    InputBox.Text = "";

                    if (currentStudent < totalStudents)
                    {
                        Prompt.Text = $"Студент №{currentStudent + 1}: Введите код языка";
                    }
                    else
                    {
                        Prompt.Text = "Опрос завершен!";
                        ShowResults();
                        ResultButton.IsEnabled = false;
                    }
                }
                else
                {
                    Result.Text = "Ошибка! Введите число от 0 до 3";
                }
            }
            else
            {
                Result.Text = "Ошибка! Введите число";
            }
        }
        private void ShowResults()
        {
            Result.Text = $"РЕЗУЛЬТАТЫ\n" +
                         $"Всего опрошено: {totalStudents}\n" +
                         $"Английский: {countEnglish} чел.\n" +
                         $"Немецкий:   {countGerman} чел.\n" +
                         $"Французский: {countFrench} чел.\n" +
                         $"Не изучают: {countNone} чел.\n";
        }
        private void StartNewSurvey()
        {
            totalStudents = 0;
            currentStudent = 0;
            countEnglish = 0;
            countGerman = 0;
            countFrench = 0;
            countNone = 0;

            Students.Text = "";
            InputBox.Text = "";
            Prompt.Text = "Введите количество студентов и нажмите 'Начать'";
            Result.Text = "";
            ResultButton.IsEnabled = false;
        }
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewSurvey();
        }

        private void Button6_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}