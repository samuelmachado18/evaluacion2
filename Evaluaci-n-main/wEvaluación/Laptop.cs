using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public class Laptop : Dispositivo
    {
        //Calcula el 15% del Costo Base para Laptop
        public override double CalcularMantenimiento()
        {
            return CostoBase * 0.15;
        }
    }

}
