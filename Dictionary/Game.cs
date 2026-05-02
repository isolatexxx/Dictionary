using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dictionary
{
    public partial class Game : Form
    {
        public Game()
        {
            InitializeComponent();
            
        }

        
        private int textBoxCounter = 1;
        public int CountTextBox() { return groupBox1.Controls.OfType<TextBox>().Count(); }

        // 2
        private Point CalculatePosition (int playerNumber)
        {
            int startX = 25;       // Левая колонка
            int startY = 89;      // Верхняя позиция
            int stepY = 39;        // Шаг по вертикали
            int columnWidth = 170; // Расстояние между колонками

            int index = playerNumber - 1;   // Превращаем в 0-based индекс
            int column = index / 5;         // 0 = левая, 1 = правая колонка
            int row = index % 5;            // Номер строки (0-4)

            return new Point(startX + column * columnWidth, startY + row * stepY);
        }

        private void CreatePlayerTextBox (int playerNumber)
        {
            TextBox newTextBox = new TextBox();
            newTextBox.ForeColor = Color.Black;
            newTextBox.BackColor = Color.FromArgb(163, 224, 255);
            newTextBox.Size = new Size(156, 26);
            newTextBox.Font = new Font("Courier New", 12);
            newTextBox.TextAlign = HorizontalAlignment.Center;
            newTextBox.BorderStyle = BorderStyle.FixedSingle;
            newTextBox.Name = "textBox_" + playerNumber;
            newTextBox.Text = "Игрок " + playerNumber;
            newTextBox.Location = CalculatePosition(playerNumber);

            groupBox1.Controls.Add(newTextBox);
        }

        private void Game_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }




        private void buttonBack_Click(object sender, EventArgs e)
        {
            Main main = new Main();
            this.Hide();
            main.ShowDialog();
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            if (CountTextBox() == 10)
            {
                MessageBox.Show("Максимальное количество игроков: 10", "Ошибка!", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            textBoxCounter++;
            CreatePlayerTextBox(textBoxCounter);
        }

        private void buttonMinus_Click(object sender, EventArgs e)
        {
            if (CountTextBox() == 1) {
                MessageBox.Show("Минимальное количество игроков: 1", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            // Ищем TextBox по имени (последний добавленный)
            string lastName = "textBox_" + textBoxCounter;
            Control[] found = groupBox1.Controls.Find(lastName, false);

            if (found.Length > 0 && found[0] is TextBox textBox)
            {
                groupBox1.Controls.Remove(textBox);
                textBox.Dispose(); // Освобождаем ресурсы
            }

            textBoxCounter--;
        }

        private void buttonRename_Click(object sender, EventArgs e)
        {

        }

        
    }
}
