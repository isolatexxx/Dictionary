using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dictionary
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonGame_Click(object sender, EventArgs e)
        {
            Game game = new Game();
            game.Owner = this;
            this.Hide();
            game.ShowDialog();
        }
    }
}
