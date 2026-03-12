using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio_de_repaso__3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<Dato> datos = new List<Dato>();
        List<DatosPropietario> datosPropietarios = new List<DatosPropietario>();
        List<Reporte> reportes = new List<Reporte>();

        private void Mostrar()
        {
            
        }

        private void buttonGuardarDatos_Click(object sender, EventArgs e)
        {
            Dato dato = new Dato();
            dato.Dpi = textBoxDpi.Text;
            dato.Nombre = textBoxNombre.Text;
            dato.Apellido = textBoxApellido.Text;

            datos.Add(dato);
            
        }

        private void buttonGuardarPropietario_Click(object sender, EventArgs e)
        {
            DatosPropietario datosPropietario = new DatosPropietario();
            datosPropietario.NumeroCasa = textBoxNombre.Text;
            datosPropietario.Dpidueno = textBoxDpiDueno.Text;
            datosPropietario.Cuota =    Convert.ToDecimal (numericUpDownCuotaMantenimiento.Text);

            datosPropietarios.Add(datosPropietario);
        }

        private void buttonReporte_Click(object sender, EventArgs e)
        {
            foreach (var dato in datos)
            {
                foreach (var datosPropietario in datosPropietarios )
                {
                    if (dato.Dpi == datosPropietario.Dpidueno)
                    {
                        Reporte reporte = new Reporte();
                        reporte.NombrePropietario = dato.Nombre;
                        reporte.ApellidoPropietario = dato.Apellido;
                        reporte.NumeroCasa = datosPropietario.NumeroCasa;
                        reporte.CuotaMantenimiento = Convert.ToDecimal (datosPropietario.Cuota);
                        
                        reportes.Add(reporte);
                        
                    }
                }
                

            }
        }
    }
}
