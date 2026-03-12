using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio_de_repaso__3
{
    internal class Reporte
    {
        String nombrePropietario;
        String apellidoPropietario;
        String numeroCasa;
        Decimal cuotaMantenimiento;

        public string NombrePropietario { get => nombrePropietario; set => nombrePropietario = value; }
        public string ApellidoPropietario { get => apellidoPropietario; set => apellidoPropietario = value; }
        public string NumeroCasa { get => numeroCasa; set => numeroCasa = value; }
        public decimal CuotaMantenimiento { get => cuotaMantenimiento; set => cuotaMantenimiento = value; }
    }
}
