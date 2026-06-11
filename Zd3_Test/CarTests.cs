using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Zad3_Playlist;

namespace Zd3_Test
{
    [TestClass]
    public class CarTests
    {
        // Тест 1: проверяем Q для машины
        [TestMethod]
        public void TestQ()
        {
            Car c = new Car(1000, 10, 2000);
            double rez = c.Q; // 1000 / 10 = 100
            Assert.AreEqual(100, rez, 0.1);
        }

        // Тест 2: проверяем Qp для обычной машины
        [TestMethod]
        public void TestQp()
        {
            Car c = new Car(1000, 10, 2000);
            double rez = c.Qp; // 100 * 1.15 * 2000 = 230000
            Assert.AreEqual(230000, rez, 0.1);
        }

        // Тест 3: проверяем Qp для спортивной машины
        [TestMethod]
        public void TestSportQp()
        {
            SportCar s = new SportCar();
            s.Probeg = 1000;
            s.Rashod = 10;
            s.Year = 2000;
            s.Horsepower = 300;

            double rez = s.Qp; // 230000 * 1.3 = 299000
            Assert.AreEqual(299000, rez, 0.1);
        }

        // Тест 4: проверяем что спорткар наследуется от машины
        [TestMethod]
        public void TestSportIsCar()
        {
            SportCar s = new SportCar();
            Assert.IsTrue(s is Car);
        }
    }
}
