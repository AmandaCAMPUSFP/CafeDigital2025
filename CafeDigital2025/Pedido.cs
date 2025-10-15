using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeDigital2025
{
    public partial class Pedido : Form
    {
        public Pedido()
        {
            InitializeComponent();
            AplicarEstilo(this);
        }
        private void AplicarEstilo(Form formulario)
        {
            // Fondo principal rosa clarito
            formulario.BackColor = ColorTranslator.FromHtml("#FFE4EC");
            formulario.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            formulario.ForeColor = Color.Black; // Texto negro general

            foreach (Control ctrl in formulario.Controls)
            {
                // Botones específicos por nombre
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.MouseOverBackColor = Color.DarkGray; // Hover por defecto
                    btn.TextAlign = ContentAlignment.MiddleCenter; // Texto centrado

                    if (btn.Name == "button1")
                    {
                        btn.BackColor = Color.Green;
                        btn.ForeColor = Color.White;
                        btn.FlatAppearance.BorderColor = Color.DarkGreen;
                        btn.FlatAppearance.MouseOverBackColor = Color.DarkGreen;
                    }
                    else if (btn.Name == "button2")
                    {
                        btn.BackColor = Color.Red;
                        btn.ForeColor = Color.White;
                        btn.FlatAppearance.BorderColor = Color.DarkRed;
                        btn.FlatAppearance.MouseOverBackColor = Color.DarkRed;
                    }
                    else if (btn.Name == "button3")
                    {
                        btn.BackColor = Color.Gray;
                        btn.ForeColor = Color.White;
                        btn.FlatAppearance.BorderColor = Color.DimGray;
                        btn.FlatAppearance.MouseOverBackColor = Color.DimGray;
                    }
                }
                // Labels específicos
                else if (ctrl is Label lbl)
                {
                    lbl.TextAlign = ContentAlignment.MiddleCenter; // Texto centrado

                    if (lbl.Name == "label2")
                        lbl.ForeColor = Color.White; // Label2 blanco
                    else if (lbl.Name == "label3")
                        lbl.ForeColor = Color.PaleVioletRed; // Label3 rosa
                    else
                        lbl.ForeColor = Color.Black; // Otros labels negro
                }
                // Cuadros de texto
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.Black;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.TextAlign = HorizontalAlignment.Center;
                }
                // ComboBox
                else if (ctrl is ComboBox cmb)
                {
                    cmb.BackColor = Color.White;
                    cmb.ForeColor = Color.Black;
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                // NumericUpDown
                else if (ctrl is NumericUpDown num)
                {
                    num.BackColor = Color.White;
                    num.ForeColor = Color.Black;
                    num.BorderStyle = BorderStyle.FixedSingle;
                    num.TextAlign = HorizontalAlignment.Center;
                }
                // Paneles
                else if (ctrl is Panel pnl)
                {
                    pnl.BackColor = Color.White;
                }
                // MenuStrip
                else if (ctrl is MenuStrip menu)
                {
                    menu.BackColor = Color.White;
                    menu.ForeColor = Color.Black;
                    foreach (ToolStripMenuItem item in menu.Items)
                    {
                        item.BackColor = Color.White;
                        item.ForeColor = Color.Black;
                    }
                }
            }
        }


        private void Pedido_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
