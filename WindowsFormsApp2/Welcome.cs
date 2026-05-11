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
    public partial class Welcome : Form
    {
        public Welcome()
        {
            
            InitializeComponent();
            label2.Text = State.Name;
            label2.Left = (this.ClientSize.Width - label2.Width) / 2;

            this.BackColor = ColorTranslator.FromHtml("#1A202C");

            button1.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button1.ForeColor = ColorTranslator.FromHtml("#2D3748");

            label1.ForeColor = ColorTranslator.FromHtml("#DBEAFE");

            label2.ForeColor = ColorTranslator.FromHtml("#F6AD55");

            label3.ForeColor = ColorTranslator.FromHtml("#64748B");

            label4.ForeColor = ColorTranslator.FromHtml("#64748B");
            CenterControls();
        }

        private void CenterControls()
        {
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Left = (this.ClientSize.Width - ctrl.Width) / 2;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            Rules newForm = new Rules();
            newForm.ShowDialog();
            Close();
        }
    }
}
