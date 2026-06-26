namespace SimuladorMatricula
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           //INSTANCIA A LA CLASE PROCESOS DONDE SE OBTENDRA LE METODO DE CALCULO Y REGISTRO DE DATOS
            Procesos pros = new Procesos();
            //INSTANCIA EL METODO (clave) DE LA CLASE PROCESOS CON EL PARAMETRO QUE ES LA CLAVE QUE SE DIGITA
            pros.clave(Clave.Text);
            //OCULTA LA PANTALLA DE CLAVE UNA SE VEZ TENGA INGRESO AL SISTEMA
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}