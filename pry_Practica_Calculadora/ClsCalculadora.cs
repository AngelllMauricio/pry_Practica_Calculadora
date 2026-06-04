using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pry_Practica_Calculadora
{
    internal class ClsCalculadora
    {
        public double numero1 {  get; set; }
        public double numero2 { get; set; }

         public double sumar() { return numero1 + numero2; }

        public double restar() { return numero1 - numero2; }

        public double multiplicar() { return numero1 * numero2; }

        public double dividir() { return numero1 / numero2; }
    }
}
