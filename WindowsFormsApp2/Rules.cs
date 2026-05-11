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
    public partial class Rules : Form
    {
        public Rules()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#1A202C");
            label1.ForeColor = ColorTranslator.FromHtml("#F6AD55");
            label2.ForeColor = ColorTranslator.FromHtml("#DBEAFE");
            label3.ForeColor = ColorTranslator.FromHtml("#DBEAFE");
            label4.ForeColor = ColorTranslator.FromHtml("#DBEAFE");
            label5.ForeColor = ColorTranslator.FromHtml("#DBEAFE");
            checkBox1.ForeColor = ColorTranslator.FromHtml("#4A5568");
            button1.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button1.ForeColor = ColorTranslator.FromHtml("#2D3748");

            button1.Left = (this.ClientSize.Width - button1.Width) / 2;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            button1.Enabled = checkBox1.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            SplashScreen newForm = new SplashScreen();
            newForm.ShowDialog();
            Close();
        }
    }
}
