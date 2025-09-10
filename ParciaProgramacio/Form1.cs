using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParciaProgramacio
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

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double Monto = double.Parse(txbMonto.Text);
            double Resultado = 0;

            double[][] Tabla = new double[][] {
                new double[] { 0.01, 500, 1.5, 0 },
                new double[] { 500.01, 1000, 3, 3 },
                new double[] { 1000.01, 2000, 3, 3 },
                new double[] { 2000.01, 3000, 6, 3 },
                new double[] { 3000.01, 6000, 9, 2 },
                new double[] { 8000.01, 18000, 15, 2 },
                new double[] { 18000, 30000, 39, 2 },
                new double[] { 30000.01, 60000, 63, 1 },
                new double[] { 60000.01, 100000, 93, 080 },
                new double[] { 100000.01, 200000, 125, 07 },
                new double[] { 200000.01, 300000, 195, 0.6 },
                new double[] { 300000.01, 400000, 255, 0.45 },
                new double[] { 400000.01, 500000, 300, 0.4 },
                new double[] { 500000.01, 1000000, 340, 0.30 },
                new double[] { 1000000, 99999999, 490, 0.18 },
            };
            foreach (var columna in Tabla)
            {
                double desde = columna[0];
                double hasta = columna[1];
                double precio = columna[2];
                double adicional = columna[3];

                if (Monto >= desde && Monto <= hasta)
                {
                    Resultado = ((Monto - desde) / 1000) * adicional + precio;
                    break;
                }

                

            }


            lblRespuestaa.Text = "La respuesta es: $ " + Resultado.ToString();



        }

        private void btnCalcularArea_Click(object sender, EventArgs e)
        {
            double CalcularResul = double.Parse(txbIngreseLaCantidad.Text);
            double Resultadooo = 0;
            int  de = cmbDe.SelectedIndex;
            int a = cmbA.SelectedIndex;

            String[] lista = new string[] {
                "Pie Cuadrado", "Vara Cuadrada", "Yarda Cudrada", "Metro Cuadrado", "Tareas", "Manzanas", "Hectareas" };

            double[] valores = new double[] {
                0.092903, 0.835464, 0.836127, 1, 437.5, 7000, 10000};

           double calculo = CalcularResul * valores[de];
            Resultadooo = ((CalcularResul * valores[de]) / valores[a]);

            lblRespuestaArea.Text = "La respuesta es: " + Resultadooo.ToString();

        }
    }
}

