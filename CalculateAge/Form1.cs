using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculateAge
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int CalculateAge(int birthYear, int currentYear)
        {
            int age = currentYear - birthYear;
            return age;
        }

        private void buttonCalculate_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxBirthYear.Text) ||
                string.IsNullOrEmpty(textBoxCurrentYear.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Предупреждение");
                return;
            }

            if (!int.TryParse(textBoxBirthYear.Text, out int birthYear))
            {
                MessageBox.Show("Введите корректный год рождения (целое число)!", "Ошибка");
                return;
            }

            if (!int.TryParse(textBoxCurrentYear.Text, out int currentYear))
            {
                MessageBox.Show("Введите корректный текущий год (целое число)!", "Ошибка");
                return;
            }

            if (birthYear > currentYear)
            {
                MessageBox.Show("Год рождения не может быть больше текущего года!", "Ошибка");
                return;
            }

            int age = CalculateAge(birthYear, currentYear);

            labelResult.Text = $"Ваш возраст: {age} лет";
        }
    }
}