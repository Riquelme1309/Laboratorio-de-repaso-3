using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio_de_repaso__3
{
    internal class DatosPropietario
    {
        String numeroCasa;
        String dpidueno;
        Decimal cuota;

        public string NumeroCasa { get => numeroCasa; set => numeroCasa = value; }
        public string Dpidueno { get => dpidueno; set => dpidueno = value; }
        public decimal Cuota { get => cuota; set => cuota = value; }
    }
}
