using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace ConsoleApp1
{
    public class MainForm : Form
    {
        Button Prijava = new Button();
        TextBox Ime = new TextBox();
        TextBox Lozinka = new TextBox();

        public MainForm()
        {
            this.Text = "Moja prva forma";
            this.Size = new System.Drawing.Size(400, 300);
            Prijava.Text = "Prijava";
            Prijava.Location = new System.Drawing.Point(150, 200);
            Ime.Location = new System.Drawing.Point(150, 100);
            Lozinka.Location = new System.Drawing.Point(150, 150);
            this.Controls.Add(Prijava);
            this.Controls.Add(Ime);
            this.Controls.Add(Lozinka);
            Prijava.Click += Prijava_Click;
        }

        // Removed duplicate method definition to resolve ambiguity
        private void Prijava_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Ime: {Ime.Text}, Lozinka: {Lozinka.Text}");
        }
    }
}
