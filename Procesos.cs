using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorMatricula
{
  
    internal class Procesos
    {

        
        //CREA METODO (clave) PARA VALIDAR CONTRASEÑA DE INGRESO
        public void clave(string clave ) {
            //INSTANCIA AL FORMULARIO PRINCIPAL EL CUAL SE ABRIRA AL CUMPLIR LA CONDICION DE LA CLAVE
            Principal princlv = new Principal();
            //INSTANCIA A LA VENTANA QUE PIDE LA CLAVE DE INGRESO
            Form1 form = new Form1();
          
            //CONDICIONAL QUE VALIDA SI LA CLAVE INGRESADA ES CORRECTA Y EJECUTAR EL PROGRAMA 
            if (clave == "123") {
                princlv.Show();    
            }
            else {
                MessageBox.Show("INCORRECTO");
            }
            
        }

        //INSTANCIA DE EL FORMULARIO RESULTADOS DONDE SE VERA EL CALCULO OBTENIDO FINAL
        Resultados resul = new Resultados();
        //METODO PARA REGISTRAR NOMBRE E IDENTIFICACION EN LOS RESULTADOS
        public void nombres(string nomb ,string id) {   
            resul.RNombres.Text= nomb;
              resul.ID2.Text= id;
        }

   
        //SE CREA EL METODO (procesos) QUE REALZIARA LOS CALCULOS , EL CUAL SERA INSTANCIADO DESDE EL BOTON DEL FORMULARIO PRINCIPAL
        public void procesos(bool homb,bool mujr, int credits , int elect , string electsNomb ,int estrts ) {
            //CONDICIONAL PARA VALIDAR EL SEXO HOMBRE/ MUJER
            if (homb == true) {
                resul.GENERO2.Text = "HOMBRE";
            }
            if (mujr == true) {
                resul.GENERO2.Text = "MUJER";
            }
            if (mujr == false && homb == false)
            {
                MessageBox.Show("SELECCIONE GENERO");
                //RETURN DEVUELVE AL FORMULARIO Y NO PERMITE CONTINUAR HASTA QUE SE CUMPLA LA CONDICION
                return;
            }
            //VARIABLE PARA OBTENER EL NUMERO DE CREDITOS SELECCIONADOS
            //CUAL SE IMPRIME EN LOS RESULTADOS LA CANTIDAD SELECCIONADA DE CREDITOS
            int creditos =credits;
            resul.CREDITOS2.Text= creditos.ToString();
            //VARIABLE QUE MULTIPLICA LA CANTIDAD DE CREDITOS ELEGIDOS POR COP $123.000 VALOR DE CADA CREDITO UNITARIO
            //E IMPRIME EL RESULTADO EN LA PANTALLA DE RESULTADOS 
            int costoCreditos = creditos * 123000;
            resul.COSTOCRED.Text = costoCreditos.ToString();
            //VARIABLE PARA OBTENER EL VALOR ELEGIDO EN SI7NO POR CERTIFICADO ELECTORAL 
            //SE IMPRIME EN PANTALLA RESULTADOS SI/NO
            int electoral = elect;
            resul.ELECTORAL2.Text = electsNomb;
            //SE INICIAN VARIABLES PARA CALUCLAR DESCUENTO Y VALOR DESCUENTO POR CERTIFICADO ELECTORAL
            int descuento = 0;
            int valoresdscto = 0;
            //CONDICIONAL PARA EFECTUAR EL DESCUENTO DEL 10% SI HAY CERFTICADO DE LO CONTRARIO NO APLICA DESCUENTO
            if (electoral == 0 ) {
                descuento = costoCreditos * 10 / 100;
                valoresdscto = descuento;
                resul.descuentoELECTO.Text = valoresdscto.ToString();
                resul.Porcentaje1.Text = "10%";
            }
            if (electoral == 1) {
                resul.descuentoELECTO.Text = "SIN DESCUENTO";
                resul.Porcentaje1.Text = "0%";
            }
            if (electoral != 0 && electoral != 1 ) {
                MessageBox.Show("SELECCIONE CERTIFICADO ELECTORAL");
            }
            //VARIABLE NUMERICA PARA OBTENER EL ESTRATO SELECCIONADO
            //SE IMPRIME EN RESULTADOS EL VALOR SELECCIONADO 
            int estratos = estrts;
            resul.Estratos2.Text = estratos.ToString();
            //SE INICIA LA VARIABLE NUMERICA CON LA QUE SEEFECTUARA EL CALCULO DE DESCUENTO POR ESTRATO
            int dsctoEstrato = 0;
            //CONDICIONAL PARA HACER DESCEUNTO DEL 15%,10% O 5% DEPENDIENDO AL ESTRATO ELEGIDO
            if (estratos == 1 || estratos == 2) {
                dsctoEstrato = costoCreditos * 15 / 100;
                resul.dsctoESTRATO.Text = dsctoEstrato.ToString();
                resul.Porcentaje2.Text = "15%";
            }
            if (estratos == 3 || estratos == 4 ) {
                dsctoEstrato = costoCreditos * 10 / 100;
                resul.dsctoESTRATO.Text = dsctoEstrato.ToString();
                resul.Porcentaje2.Text = "10%";
            }
            if (estratos == 5 || estratos == 6) {
                dsctoEstrato = costoCreditos * 5 / 100;
                resul.dsctoESTRATO.Text = dsctoEstrato.ToString();
                resul.Porcentaje2.Text = "5%"; 
            }
            //VARIABLES QUE SUMA LOS DESCUENTOS OBTENIDOS 
            int totalDescuentos = valoresdscto + dsctoEstrato;
            //VARIABLE PARA RESTAR EL TOTAL DE DESCUENTOS OBTENIDOS AL VALOR TOTAL DE MATRICULA 
            //SE IMPRIME EL TOTAL EN PANTALLA RESULTADOS
            float total =  costoCreditos - totalDescuentos; 
            resul.TOTAL.Text = "COP $: "+ total.ToString();
            //MUESTRA LA PANTALLA RESULTADOS CON LOS CALCULOS OBTENIDOS 
            resul.Show();

        }
    }
}
