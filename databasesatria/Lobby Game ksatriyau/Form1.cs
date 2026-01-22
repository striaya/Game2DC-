using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lobby_Game_ksatriyau
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Button startButton = new Button();
            startButton.Text = "Start Game";
            startButton.Click += (s, e) =>
            {
                Form1 gameForm = new Form1();
                gameForm.Show();
                this.Hide();
            };
            this.Controls.Add(startButton);
        }
    }
}
