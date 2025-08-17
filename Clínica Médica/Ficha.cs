using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_Médica
{
    public class Ficha
    {
        public string NumeroFicha { get; set; }
        public string NombrePaciente { get; set; }
        public int Edad { get; set; }
        public string Prioridad { get; set; }
        public string Especialidad { get; set; }
        public string Sintomas { get; set; }
        public string Tratamiento { get; set; }
        public string Doctor { get; set; }
        public DateTime FechaHoraRegistro { get; set; }
        public DateTime HoraEstimadaAtencion { get; set; }
    }
}
