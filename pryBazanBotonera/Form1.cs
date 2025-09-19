namespace pryBazanBotonera
{
    public partial class Form1 : Form
    {
        public Form1()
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
