using System;
using System.Windows.Forms;

namespace Lab05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSolve_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length != 1 || textBox2.Text.Length != 1 || textBox3.Text.Length != 1)
            {
                MessageBox.Show("Помилка! Заповніть всі три поля", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string combined = $"{textBox1.Text}{textBox2.Text}{textBox3.Text}";

            if (int.TryParse(combined, out int result))
            {
                MessageBox.Show($"Утворене число: {result}", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Помилка! З цих символів неможливо утворити число.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            textBox1.Focus();
        }
    }
}