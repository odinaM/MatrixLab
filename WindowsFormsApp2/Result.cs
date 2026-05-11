using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Result : Form
    {
        public Result()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#1A202C");
            label2.BackColor = Color.Transparent;
            label1.BackColor = Color.Transparent;
            label3.BackColor = Color.Transparent;
            label4.BackColor = Color.Transparent;
            panel1.BackColor = ColorTranslator.FromHtml("#2D3748");
            label2.ForeColor = ColorTranslator.FromHtml("#F6AD55");
            label3.ForeColor = ColorTranslator.FromHtml("#F6AD55");
            label4.ForeColor = ColorTranslator.FromHtml("#F6AD55");

            button3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button3.ForeColor = ColorTranslator.FromHtml("#2D3748");
            button3.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FBD38D");

            button2.BackColor = ColorTranslator.FromHtml("#2D3748");
            button2.ForeColor = ColorTranslator.FromHtml("#F6AD55");
            button2.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#4A5568");
            ShowResult();
        }
        private void ShowResult()
        {
            label2.Text = State.Name;

            label3.Text = $"{State.Score} / 20";

            label4.Text = GetMessage(State.Score);
        }
        private string GetMessage(int score)
        {
            if (score == 20)
                return "🏆 Идеально! Ты настоящий гений!";
            else if (score >= 15)
                return "🔥 Отличный результат! Так держать!";
            else if (score >= 10)
                return "👍 Хорошо! Можно ещё лучше!";
            else if (score >= 5)
                return "🙂 Неплохо, но стоит повторить материал";
            else
                return "📚 Не сдавайся! Попробуй ещё раз";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Hide();
            Rules newForm = new Rules();
            newForm.ShowDialog();
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
