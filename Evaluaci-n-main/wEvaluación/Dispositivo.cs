using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// TODO: Analizar por qué el polimorfismo no funciona como se espera.
namespace wEvaluación
{
    public class Dispositivo
    {
        public string Nombre { get; set; }
        public double CostoBase { get; set; }

        //Metodo de la clase base que se sobreescribirá en las clases derivadas
        public virtual double CalcularMantenimiento()
        {
            return CostoBase * 0.10;
        }
    }



}