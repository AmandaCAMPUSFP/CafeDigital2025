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
    public partial class Form1 : Form
    {
        public Form1()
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
                // Labels
                else if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.Black; // Todos los labels en negro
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



        private void button1_Click(object sender, EventArgs e)
        {
            Carta formCarta = new Carta();
            formCarta.Show();
        }

        private void hacerPedido_Click(object sender, EventArgs e)
        {
            Pedido formPedido = new Pedido();
            formPedido.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

     

    }
}
