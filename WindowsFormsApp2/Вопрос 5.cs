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
    public partial class Вопрос_5 : Form
    {
        public Вопрос_5()
        {
            InitializeComponent();

            this.BackColor = ColorTranslator.FromHtml("#1A202C");
            label1.ForeColor = ColorTranslator.FromHtml("#DBEAFE");
            label3.ForeColor = ColorTranslator.FromHtml("#DBEAFE");

            panel1.BackColor = ColorTranslator.FromHtml("#4A5568");
            panel2.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel4.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel5.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel6.BackColor = ColorTranslator.FromHtml("#F6AD55");


            Label label2 = new Label();
            label2.Text = "Вопрос 5 из 20";
            label2.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Bold);
            label2.ForeColor = ColorTranslator.FromHtml("#F5A519");
            label2.AutoSize = true;
            this.Controls.Add(label2);
            int centerX = (this.ClientSize.Width - label2.Width) / 2;
            label2.Location = new Point(centerX, 35);

            button3.Left = (this.ClientSize.Width - button3.Width) / 2;
            button3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button3.ForeColor = ColorTranslator.FromHtml("#2D3748");
            button3.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FBD38D");
            textBox1.TextChanged += (s, e) => button3.Text = "Следующий вопрос";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Пожалуйста, заполни поле!", "Ошибка",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            button3.Text = "Следующий вопрос";

            if (textBox1.Text == "age" || textBox1.Text == "userage")
            {
                State.Score++;
                State.Results[4] = "Верно";
            }
            else
            {
                State.Results[4] = "Ошибка";
            }
            Hide();
            Вопрос_6 newForm = new Вопрос_6();
            newForm.ShowDialog();
            Close();
        }
    }
}
