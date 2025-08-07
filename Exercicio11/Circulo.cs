using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Exercicios.Exercicio11
{
    internal class Circulo
    {
        using System;

namespace Geometria
    {
        public class Circulo : Forma
        {
            public double Raio { get; set; }

            public Circulo(double raio)
            {
                Raio = raio;
            }

            public override double CalcularArea()
            {
                return Math.PI * Math.Pow(Raio, 2);
            }
        }
    }

}
}
