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
    public partial class WellDone : Form
    {
        public WellDone()
        {
            InitializeComponent();
            

            this.BackColor = ColorTranslator.FromHtml("#1A202C");
            label2.ForeColor = ColorTranslator.FromHtml("#F6AD55");

            label2.Text = $"🎉 {State.Name}, тест успешно завершён!";
            button3.Left = (this.ClientSize.Width - button3.Width) / 2;
            button3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button3.ForeColor = ColorTranslator.FromHtml("#2D3748");
            button3.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FBD38D");
            CenterControls();
        }

        private void CenterControls()
        {
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Left = (this.ClientSize.Width - ctrl.Width) / 2;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Hide();
            Processing newForm = new Processing();
            newForm.ShowDialog();
            Close();
        }
    }
}
