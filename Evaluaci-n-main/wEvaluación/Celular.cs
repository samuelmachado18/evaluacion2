using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public class Celular : Dispositivo
    {
        //Calcula el 10% del Costo Base para Celular
        public override double CalcularMantenimiento()
        {
            return (CostoBase * 0.1);
        }
    }
}
