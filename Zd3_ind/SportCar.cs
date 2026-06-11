using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zad3_Playlist
{
    public class SportCar : Car
    {
        public double Horsepower { get; set; } // дополнительное свойство

        // Переопределяем Qp с повышающим коэффициентом (спортивный налог)
        public override double Qp => base.Qp * 1.3;

        public override string ToString()
        {
            return $"[Спорт] Год:{Year} {Horsepower}л.с. Пробег:{Probeg}км Q:{Q:F2} Qp:{Qp:F2}";
        }
    }
}
