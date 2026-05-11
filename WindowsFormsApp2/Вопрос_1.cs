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
    public partial class Вопрос_1 : Form
    {
        public Вопрос_1()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#1A202C");
            label1.ForeColor = ColorTranslator.FromHtml("#DBEAFE");

            radioButton1.ForeColor = ColorTranslator.FromHtml("#E2E8F0");
            radioButton2.ForeColor = ColorTranslator.FromHtml("#E2E8F0");
            radioButton3.ForeColor = ColorTranslator.FromHtml("#E2E8F0");
            radioButton4.ForeColor = ColorTranslator.FromHtml("#E2E8F0");

            panel1.BackColor = ColorTranslator.FromHtml("#4A5568"); 
            panel2.BackColor = ColorTranslator.FromHtml("#F6AD55");  

            Label label2 = new Label();
            label2.Text = "Вопрос 1 из 20";
            label2.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Bold);
            label2.ForeColor = ColorTranslator.FromHtml("#F5A519"); 
            label2.AutoSize = true;
            this.Controls.Add(label2);
            int centerX = (this.ClientSize.Width - label2.Width) / 2;
            label2.Location = new Point(centerX, 35);
            this.ActiveControl = label2; // Убирает фокус с радиокнопок на лейбл
            radioButton1.Checked = false;
            label2.Anchor = AnchorStyles.None;

            button3.Left = (this.ClientSize.Width - button3.Width) / 2;
            button3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button3.ForeColor = ColorTranslator.FromHtml("#2D3748");
            button3.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FBD38D");

            foreach (RadioButton rb in new[] { radioButton1, radioButton2, radioButton3, radioButton4 })
            {
                rb.Click += (s, e) => button3.Text = "Следующий вопрос";
            }
            CenterControls();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked && !radioButton4.Checked)
            {
                MessageBox.Show("Пожалуйста, выбери вариант ответа!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (radioButton3.Checked)
            {
                State.Score++;
                State.Results[0] = "Верно";
            }
            else
            {
                State.Results[0] = "Ошибка";
            }
            //переход на следующую страницу
            Hide();
            Вопрос_2 newForm = new Вопрос_2();
            newForm.ShowDialog();
            Close();
        }
        private void CenterControls()
        {
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Left = (this.ClientSize.Width - ctrl.Width) / 2;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
