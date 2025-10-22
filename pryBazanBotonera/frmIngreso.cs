namespace pryBazanBotonera
{
    public partial class frmIngreso : Form
    {
        public frmIngreso()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            frmPrograma ventanaPrograma = new frmPrograma();
            ventanaPrograma.Show();
        }
    }
}
