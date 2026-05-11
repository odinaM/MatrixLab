using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
namespace WindowsFormsApp2
{
    public partial class Вопрос_6 : Form
    {
        private Label draggedLabel;
        private Point offset;

        private const int SNAP_DISTANCE = 80;

        private Dictionary<Label, Point> startPositions = new Dictionary<Label, Point>();

        public Вопрос_6()
        {
            InitializeComponent();
            CheckFinish();

            InitLabel(label3);
            InitLabel(label4);

            startPositions[label3] = label3.Location;
            startPositions[label4] = label4.Location;

            this.BackColor = ColorTranslator.FromHtml("#1A202C");
            label1.ForeColor = ColorTranslator.FromHtml("#DBEAFE");
            this.label2.ForeColor = ColorTranslator.FromHtml("#4A5568");
            label3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            label3.ForeColor = ColorTranslator.FromHtml("#2D3748");
            label4.BackColor = ColorTranslator.FromHtml("#F6AD55");
            label4.ForeColor = ColorTranslator.FromHtml("#2D3748");

            panel1.BackColor = ColorTranslator.FromHtml("#4A5568");
            panel2.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel4.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel5.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel6.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel7.BackColor = ColorTranslator.FromHtml("#F6AD55");

            Label label2 = new Label();
            label2.Text = "Вопрос 6 из 20";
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
        }

        private void InitLabel(Label lbl)
        {
            lbl.Cursor = Cursors.Hand;
            lbl.MouseDown += DragStart;
            lbl.MouseMove += DragMove;
            lbl.MouseUp += DragEnd;
        }
        private void DragStart(object sender, MouseEventArgs e)
        {
            draggedLabel = (Label)sender;
            offset = e.Location;

            draggedLabel.BringToFront();
        }
        private void DragMove(object sender, MouseEventArgs e)
        {
            if (draggedLabel == null || e.Button != MouseButtons.Left)
                return;

            Point mouse = this.PointToClient(MousePosition);

            draggedLabel.Left = mouse.X - offset.X;
            draggedLabel.Top = mouse.Y - offset.Y;
        }
        private void DragEnd(object sender, MouseEventArgs e)
        {
            if (draggedLabel == null)
                return;

            Panel target = GetTargetPanel();

            bool correct =
                (target == drop1 && draggedLabel.Text == "3") ||
                (target == drop2 && draggedLabel.Text == "4");

            if (target != null && correct)
            {
                SnapToCenter(draggedLabel, target);
                draggedLabel.Parent = target;

                draggedLabel.Enabled = false;
                draggedLabel.BackColor = Color.LightGreen;
            }
            else if (target != null)
            {
                ResetLabel(draggedLabel);
            }
            else
            {
                ResetLabel(draggedLabel);
            }

            draggedLabel = null;
            CheckFinish();
        }
        private Panel GetTargetPanel()
        {
            if (IsOver(draggedLabel, drop1)) return drop1;
            if (IsOver(draggedLabel, drop2)) return drop2;
            return null;
        }
        private bool IsOver(Control a, Control b)
        {
            Rectangle rectA = new Rectangle(
                a.Parent.PointToScreen(a.Location),
                a.Size
            );

            Rectangle rectB = new Rectangle(
                b.Parent.PointToScreen(b.Location),
                b.Size
            );

            return rectA.IntersectsWith(rectB);
        }
        private void SnapToCenter(Label lbl, Panel panel)
        {
            lbl.Parent = panel;

            lbl.Location = new Point(
                (panel.Width - lbl.Width) / 2,
                (panel.Height - lbl.Height) / 2
            );
        }
        private void ResetLabel(Label lbl)
        {
            lbl.Parent = this;

            if (startPositions.ContainsKey(lbl))
                lbl.Location = startPositions[lbl];

            lbl.BackColor = Color.White;
            CheckFinish();
        }

        private void CheckFinish()
        {
            bool s1Full = !string.IsNullOrEmpty(drop1.Controls.Count > 0 ? drop1.Controls[0].Text : "");
            bool s2Full = !string.IsNullOrEmpty(drop2.Controls.Count > 0 ? drop2.Controls[0].Text : "");
            bool isCorrect = false;

            if (drop1.Controls.Count > 0 && drop2.Controls.Count > 0)
            {
                isCorrect = drop1.Controls[0].Text == "3" && drop2.Controls[0].Text == "4";
            }

            if (isCorrect)
            {
                button3.Enabled = true;
                button3.Text = "Следующий вопрос";
                button3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            }
            else if (s1Full && s2Full)
            {
                button3.Enabled = false;
                button3.Text = "Ошибка!";
                button3.BackColor = Color.LightCoral;
            }
            else
            {
                button3.Enabled = false;
                button3.Text = "Проверить";
                button3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (button3.Enabled)
            {
                State.Score++;
                State.Results[5] = "Верно";
            }
            else
            {
                State.Results[5] = "Ошибка";
            }
            Hide();
            Вопрос_7 newForm = new Вопрос_7();
            newForm.ShowDialog();
            Close();
        }
    }
}
