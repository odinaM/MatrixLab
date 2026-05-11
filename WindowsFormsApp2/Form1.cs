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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = ColorTranslator.FromHtml("#F6AD55");

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = ColorTranslator.FromHtml("#718096");

            button1.Parent = pictureBox1;
            button1.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button1.ForeColor = ColorTranslator.FromHtml("#2D3748");
            button1.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FBD38D");

            button2.Parent = pictureBox1;
            button2.BackColor = ColorTranslator.FromHtml("#2D3748");
            button2.ForeColor = ColorTranslator.FromHtml("#F6AD55"); 
            button2.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#4A5568");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            Registration newForm = new Registration();
            newForm.ShowDialog();
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
