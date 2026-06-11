using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zad3_Playlist
{
    public class Car
    {
        // Поля
        public double Probeg { get; set; }
        public double Rashod { get; set; }
        public int Year { get; set; }

        // Конструктор по умолчанию
        public Car() { }

        // Конструктор с параметрами
        public Car(double probeg, double rashod, int year)
        {
            Probeg = probeg;
            Rashod = rashod;
            Year = year;
        }

        // Функция качества
        public virtual double Q => Probeg / Rashod;
        public virtual double Qp => Q * 1.15 * Year;

        public override string ToString()
        {
            return $"[Обычная] Год:{Year} Пробег:{Probeg}км Расход/км:{Rashod:F2}л Q:{Q:F2} Qp:{Qp:F2}";
        }
    }
}
