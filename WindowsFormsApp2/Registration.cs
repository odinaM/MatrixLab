using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();

            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = ColorTranslator.FromHtml("#F6AD55");

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = ColorTranslator.FromHtml("#64748B");

            label3.Parent = pictureBox1;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = ColorTranslator.FromHtml("#64748B");

            button1.Parent = pictureBox1;
            button1.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button1.ForeColor = ColorTranslator.FromHtml("#2D3748");
            button1.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FBD38D");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool hasError = false;
            textBox1.Focus();
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.BackColor = ColorTranslator.FromHtml("#EA3D3D");
                hasError = true;
            }
            else
            {
                textBox1.BackColor = Color.White;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.BackColor = ColorTranslator.FromHtml("#EA3D3D");
                hasError = true;
            }
            else
            {
                textBox2.BackColor = Color.White;
            }
            if (hasError)
            {
                MessageBox.Show("Заполните выделенные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            State.Name = textBox1.Text.Trim();
            State.Group = textBox2.Text.Trim();
            State.Score = 0;

            Hide();
            Welcome newForm = new Welcome();
            newForm.ShowDialog();
            Close(); 
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.BackColor = Color.White;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text.Length > 0)
            {
                textBox2.BackColor = Color.White;
            }
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool isRussian = (e.KeyChar >= 'а' && e.KeyChar <= 'я') ||
                      (e.KeyChar >= 'А' && e.KeyChar <= 'Я') ||
                      e.KeyChar == 'ё' || e.KeyChar == 'Ё';

            bool isControl = e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space;

            if (!isRussian && !isControl)
            {
                e.Handled = true;
            }
        }
    }
}

