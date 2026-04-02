using System;
using System.Windows;

namespace TK_PiT
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double sum = double.Parse(txtSum.Text.Replace(",", "."));
                int months = int.Parse(txtMonths.Text);
                double ratePercent = double.Parse(txtRate.Text.Replace(",", "."));

                if (sum <= 0 || months <= 0 || ratePercent <= 0)
                {
                    MessageBox.Show("Все поля должны быть заполнены положительными числами!", "Ошибка");
                    return;
                }

                double income = 0;

                if (rbSimple.IsChecked == true)
                {
                    // Простые проценты
                    income = sum * (ratePercent / 100) * (months / 12.0);
                }
                else
                {
                    // Сложные проценты (ежемесячно)
                    double monthlyRate = ratePercent / 100.0 / 12.0;
                    double total = sum * Math.Pow(1 + monthlyRate, months);
                    income = total - sum;
                }

                lblIncome.Content = income.ToString("N2") + " руб.";
            }
            catch
            {
                MessageBox.Show("Проверьте правильность введённых данных!", "Ошибка ввода");
            }
        }
    }
}