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
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class Window6 : Window
    {
        public Window6()
        {
            InitializeComponent();
        }

        private void OpenWindow1_Click(object sender, RoutedEventArgs e)
        {
            Window1 w1 = new Window1();
            w1.Show();
        }

        private void OpenWindow2_Click(object sender, RoutedEventArgs e)
        {
            Window2 w2 = new Window2();
            w2.Show();
        }

        private void OpenWindow3_Click(object sender, RoutedEventArgs e)
        {
            Window3 w3 = new Window3();
            w3.Show();
        }

        private void OpenWindow4_Click(object sender, RoutedEventArgs e)
        {
            Window4 w4 = new Window4();
            w4.Show();
        }

        private void OpenWindow5_Click(object sender, RoutedEventArgs e)
        {
            Window5 w5 = new Window5();
            w5.Show();
        }

        private void OpenWindow6_Click(object sender, RoutedEventArgs e)
        {
            MainWindow w7 = new MainWindow();
            w7.Show();
        }
    }
}
