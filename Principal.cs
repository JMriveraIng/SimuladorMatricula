using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimuladorMatricula
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            // INSTANCIA DE LA CLASE PROCESOS DONDE SE OBTIENEN LOS METODOS DE CALCULO
            Procesos prcs = new Procesos();
            //SE INSTANCIA LA CLASE RESULTADOS EN LA QUE SE VERAN LOS TOTALES REGISTRADOS
            Resultados rsl = new Resultados();
            

            //SE INICIAN VARIABLES BOOLEANAS PARA OBTENER LOS VALORES TRUE O FALSE DEL RADIOBUTTON HOMBRE/MUJER
            bool mjr = MUJER.Checked;
            bool hmbr= HOMBRE.Checked;
            //VARIABLES NUMERICAS PARA OBTENER LOS DATOS ELEGIDOS DE LOS COMBOBOX
            int creditos = CREDITOS.SelectedIndex + 1;
            int electoral = Electorales.SelectedIndex;
            int estratos = Estratos.SelectedIndex + 1;
            //CONVIERTE A TEXTO EL VALOR SELECCIONADO DEL COMBOBOX ELECTORALES SI/NO
            string selec = Electorales.Items[electoral].ToString();

            //VARIABLES QUE OBTIENEN EL VALOR DE NOMBRE E IDENTIFICACION REGISTRADOS
            //SE IMPRIMEN DICHOS REGISTROS EN EL RESULTADO 
            string nombr = Nombres.Text;
            string id = ID.Text;
            prcs.nombres(nombr,id);

            // INSTANCIA DEL METODO(PROCESOS) CREADO EN LA CLASE PROCESOS PARA CALCULAR E IMPRIMRI LOS DATOS
            prcs.procesos(hmbr,mjr,creditos,electoral,selec, estratos);
        }
    }
}
