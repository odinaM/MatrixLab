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
    public partial class Вопрос_13 : Form
    {
        public Вопрос_13()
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
            panel3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel4.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel5.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel6.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel7.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel8.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel9.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel10.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel11.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel12.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel13.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel14.BackColor = ColorTranslator.FromHtml("#F6AD55");
            //panel15.BackColor = ColorTranslator.FromHtml("#F6AD55");
            //panel16.BackColor = ColorTranslator.FromHtml("#F6AD55");
            //panel17.BackColor = ColorTranslator.FromHtml("#F6AD55");
            //panel18.BackColor = ColorTranslator.FromHtml("#F6AD55");
            //panel19.BackColor = ColorTranslator.FromHtml("#F6AD55");
            //panel20.BackColor = ColorTranslator.FromHtml("#F6AD55");
            //panel21.BackColor = ColorTranslator.FromHtml("#F6AD55");

            Label label2 = new Label();
            label2.Text = "Вопрос 13 из 20";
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
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked && !radioButton4.Checked)
            {
                MessageBox.Show("Пожалуйста, выбери вариант ответа!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (radioButton2.Checked)
            {
                State.Score++;
                State.Results[12] = "Верно";
            }
            else
            {
                State.Results[12] = "Ошибка";
            }
            Hide();
            Вопрос_14 newForm = new Вопрос_14();
            newForm.ShowDialog();
            Close();
        }
    }
}
