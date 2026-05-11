using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Processing : Form
    {
        int progress = 0;
        Timer timer = new Timer();
        public Processing()
        {
            InitializeComponent();

            this.BackColor = ColorTranslator.FromHtml("#1A202C");

            label1.ForeColor = ColorTranslator.FromHtml("#F6AD55");
            label2.ForeColor = ColorTranslator.FromHtml("#DBEAFE");

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            this.Opacity = 0;

            timer.Interval = 30;
            timer.Tick += timer2_Tick;
            timer.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
                this.Opacity += 0.05;

            // progress
            if (progress < 100)
            {
                progress++;
                progressBar1.Value = progress;
                UpdateStatusText();
            }

            // анимация точек
            label2.Text = "Загрузка" + new string('.', progress % 4);

            if (progress >= 100)
            {
                timer.Stop();
                Hide();

                Result newForm = new Result();
                newForm.ShowDialog();

                Close();
            }
        }
            private void UpdateStatusText()
        {
            if (progress < 20) label1.Text = "Собираем ответы...";
            else if (progress < 40) label1.Text = "Проверяем..";
            else if (progress < 60) label1.Text = "Подсчитываем баллы...";
            else if (progress < 80) label1.Text = "Итоговая проверка...";
            else label1.Text = "Твой результат...";
        }
    }
    }

