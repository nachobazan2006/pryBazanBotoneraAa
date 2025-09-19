using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryBazanBotonera
{
    public partial class frmPrograma : Form
    {
        public frmPrograma()
        {
            InitializeComponent();
        }
        //Declaracion de variables globales
         string [] nombres = { "Jara", "Chino", "Longo", "Licha", "Uvita" };
         int indice = 0;
        private void btnIzquierda_Click(object sender, EventArgs e)
        {
            indice++;
            if (indice < nombres.Length + 1 )
            {
                indice++;
            }
            else
            {
                indice = 0;
            }
            
        }

        private void btnDerecha_Click(object sender, EventArgs e)
        {
            indice++;
            if (indice < nombres.Length - 1)
            {
                indice++;
            }
            else
            {
                indice = 0;
            }
            lblNombre.Text = nombres[indice];   
        }
    }
}
