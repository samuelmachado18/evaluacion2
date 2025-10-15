using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{

    public class Tablet : Dispositivo
    {
        //Calcula el 5% del Costo Base para Tablet
        public override double CalcularMantenimiento()
        {
            return (CostoBase * 0.05);
        }
    }
}
