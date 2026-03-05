using System;
using System.Windows.Forms;

namespace Task3
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void buttonAge_Click(object sender, EventArgs e)
        {
            string input = textBoxInput.Text;
            int birthYear = Convert.ToInt32(input);
            labelAge.Text = "Возраст: " + CalculateAge(birthYear, DateTime.Now.Year);
        }

        private void buttonTest1_Click(object sender, EventArgs e)
        {
            labelAge.Text = "Возраст: " + CalculateAge(1990, 2024); ;
        }

        private void buttonTest2_Click(object sender, EventArgs e)
        {
            labelAge.Text = "Возраст: " + CalculateAge(2005, 2024);
        }

        private int CalculateAge(int birthYear, int currentYear) => currentYear - birthYear;
    }
}
