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
    public partial class SplashScreen : Form
    {
        int progress = 0;

        public SplashScreen()
        {
            InitializeComponent();
            this.Opacity = 0;
            this.BackColor = ColorTranslator.FromHtml("#1A202C");
            label1.ForeColor = ColorTranslator.FromHtml("#F6AD55");
            label2.ForeColor = ColorTranslator.FromHtml("#DBEAFE");

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            timer1.Interval = 30;
            timer1.Start();

            label1.Left = (this.ClientSize.Width - label1.Width) / 2;
            label2.Left = (this.ClientSize.Width - label2.Width) / 2;
            progressBar1.Left = (this.ClientSize.Width - progressBar1.Width) / 2; 
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
            {
                this.Opacity += 0.08;
            }
            if (progress < 100)
            {
                progress++;
                progressBar1.Value = progress;
                UpdateStatusText();
            }

            //Анимация точек
            label2.Text = "Загрузка" + new string('.', progress % 4);

            if (progress >= 100)
            {
                timer1.Stop();
                Hide();
                Вопрос_1 newForm = new Вопрос_1();
                newForm.ShowDialog();
                Close();
            }
        }

        private void UpdateStatusText()
        {
            if (progress < 20) label1.Text = "Подключение компонентов...";
            else if (progress < 40) label1.Text = "Загрузка вопросов...";
            else if (progress < 60) label1.Text = "Подготовка интерфейса...";
            else if (progress < 80) label1.Text = "Проверка системы...";
            else label1.Text = "Запуск тестирования...";
        }
    }
}
