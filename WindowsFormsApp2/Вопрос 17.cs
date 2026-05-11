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
    public partial class Вопрос_17 : Form
    {
        private const int QUESTION_INDEX = 16;

        // Эффективные методы
        private readonly HashSet<string> efficientMethods = new HashSet<string>
        {
            "Buffer.BlockCopy (побайтовое копирование)",
            "Вложенные циклы for",
            "Array.Copy для каждой строки"
        };

        // Неэффективные методы
        private readonly HashSet<string> inefficientMethods = new HashSet<string>
        {
            "Вложенные циклы foreach",
            "Linq Select().ToArray()",
            "Clone() с последующим приведением"
        };

        public Вопрос_17()
        {
            InitializeComponent();


            this.BackColor = ColorTranslator.FromHtml("#1A202C");
            label1.ForeColor = ColorTranslator.FromHtml("#DBEAFE");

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
            panel15.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel16.BackColor = ColorTranslator.FromHtml("#F6AD55");
            panel17.BackColor = ColorTranslator.FromHtml("#F6AD55");

            Label label2 = new Label();
            label2.Text = "Вопрос 17 из 20";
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

            SetupDesign();
            SetupListBoxes();
            SetupDragDrop();
            FillMethodsList();

            button3.Click += Button3_Click;
        }

        //настройки дизайна
        private void SetupDesign()
        {
            BackColor = ColorTranslator.FromHtml("#1A202C");

            foreach (var gb in new[] { groupBox1, groupBox2, groupBox3 })
            {
                gb.ForeColor = Color.White;
            }

            label1.ForeColor = Color.White;

            button3.Text = "Проверить";
            button3.BackColor = ColorTranslator.FromHtml("#F6AD55");
            button3.ForeColor = Color.Black;
        }

        //настройка listbox
        private void SetupListBoxes()
        {
            foreach (var lb in new[] { listBox1, listBox2, listBox3 })
            {
                lb.ForeColor = Color.White;
                lb.BackColor = ColorTranslator.FromHtml("#4A5568");

                lb.DrawMode = DrawMode.OwnerDrawFixed;
                lb.DrawItem += UniversalListBox_DrawItem;

                lb.SelectionMode = SelectionMode.One;
            }
        }

        //drag and drop
        private void SetupDragDrop()
        {
            foreach (var lb in new[] { listBox1, listBox2, listBox3 })
            {
                lb.AllowDrop = true;

                lb.MouseDown += ListBox_MouseDown;
                lb.DragEnter += ListBox_DragEnter;
                lb.DragDrop += ListBox_DragDrop;
            }
        }

        private void ListBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            ListBox lb = sender as ListBox;

            if (lb == null)
                return;

            int index = lb.IndexFromPoint(e.Location);

            if (index == ListBox.NoMatches)
                return;

            string item = lb.Items[index].ToString();

            lb.DoDragDrop(item, DragDropEffects.Move);
        }

        private void ListBox_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.StringFormat))
            {
                e.Effect = DragDropEffects.Move;
            }
        }

        private void ListBox_DragDrop(object sender, DragEventArgs e)
        {
            ListBox targetListBox = sender as ListBox;

            if (targetListBox == null)
                return;

            string draggedItem =
                e.Data.GetData(DataFormats.StringFormat).ToString();

            RemoveFromAllLists(draggedItem);

            targetListBox.Items.Add(draggedItem);
        }

       //удалить из listbox
        private void RemoveFromAllLists(string item)
        {
            foreach (var lb in new[] { listBox1, listBox2, listBox3 })
            {
                if (lb.Items.Contains(item))
                {
                    lb.Items.Remove(item);
                }
            }
        }

        //заполнение
        private void FillMethodsList()
        {
            listBox1.Items.Clear();

            var allMethods =
                efficientMethods
                .Union(inefficientMethods)
                .OrderBy(x => Guid.NewGuid());

            foreach (var method in allMethods)
            {
                listBox1.Items.Add(method);
            }
        }

        //проверка ответа
        private void Button3_Click(object sender, EventArgs e)
        {
            // Проверка: всё ли распределено
            if (listBox1.Items.Count > 0)
            {
                MessageBox.Show(
                    $"Осталось распределить {listBox1.Items.Count} метод(ов)!",
                    "Не всё",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            bool isCorrect = CheckAnswers();

            if (isCorrect)
            {
                State.Score++;
                State.Results[16] = "Верно";

                MessageBox.Show(
                    "✅ ПРАВИЛЬНО!",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Переход только при правильном ответе
                Hide();
                Вопрос_18 newForm = new Вопрос_18();
                newForm.ShowDialog();
                Close();
            }
            else
            {
                State.Results[16] = "Ошибка";

                MessageBox.Show(
                    "❌ Есть ошибки!",
                    "Неверно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return; // остаёмся на странице
            }
        }

        //проверка списка
        private bool CheckAnswers()
        {
            foreach (var item in listBox2.Items)
            {
                if (!efficientMethods.Contains(item.ToString()))
                {
                    return false;
                }
            }

            foreach (var item in listBox3.Items)
            {
                if (!inefficientMethods.Contains(item.ToString()))
                {
                    return false;
                }
            }

            return true;
        }

        //отрисовка listbox
        private void UniversalListBox_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            ListBox lb = sender as ListBox;

            bool isSelected =
                (e.State & DrawItemState.Selected)
                == DrawItemState.Selected;

            Color backColor = ColorTranslator.FromHtml("#4A5568");
            Color selectedColor = ColorTranslator.FromHtml("#F6AD55");

            using (Brush bgBrush =
                new SolidBrush(isSelected
                ? selectedColor
                : backColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }

            using (Brush textBrush =
                new SolidBrush(isSelected
                ? Color.Black
                : Color.White))
            {
                e.Graphics.DrawString(
                    lb.Items[e.Index].ToString(),
                    e.Font,
                    textBrush,
                    e.Bounds);
            }

            e.DrawFocusRectangle();
        }
    }
}