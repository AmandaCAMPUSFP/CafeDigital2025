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
    public partial class Carta : Form
    {
        public Carta()
        {
            InitializeComponent();
            AplicarEstilo(this);
        }
        private void AplicarEstilo(Form formulario)
        {
            // Fondo principal rosa clarito
            formulario.BackColor = ColorTranslator.FromHtml("#FFE4EC"); // Rosa muy suave
            formulario.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            formulario.ForeColor = Color.Black; // Texto negro general

            foreach (Control ctrl in formulario.Controls)
            {
                // Botones
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.PaleVioletRed;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = Color.MediumVioletRed;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.MouseOverBackColor = Color.MediumVioletRed;
                }
                // Labels específicos
                else if (ctrl is Label lbl)
                {
                    if (lbl.Name == "label1")
                        lbl.ForeColor = Color.White; // Label1 blanco
                    else if (lbl.Name == "label2")
                        lbl.ForeColor = Color.PaleVioletRed; // Label2 rosa botones
                }
                // Cuadros de texto
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.Black;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                // Combos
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

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra solo este formulario (Carta)
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
