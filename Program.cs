using ConsoleApp11.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Массив и его переменные.
            Transport[] fleet = new Transport[4];//полиморфный массив базового типа.
            fleet[0] = new PublicBus("Автобус", 42.6, 25);
            fleet[1] = new ElectricScooter("Электросамокат 1", 66.6, 0);
            fleet[2] = new ElectricScooter("Электросамокат 2", 78.9, 55);
            fleet[3] = new CargoTruck("Грузовик", 34.7, 22.8, true);
            #endregion

            #region Цикл foreach
            foreach (Transport transport in fleet)
            {
                Console.WriteLine($"\nПеремещаем {transport.ID}");
                transport.DisplayInfo();
                Console.WriteLine($"{transport.ID} обошел парк:");
                transport.Move(10.0);

                //внутри foreach, потому что нам нужно использовать локал переменную transport
                #region Оператор is.
                if (transport is ElectricScooter scooter)//проверяет, совместим ли объект с указанным типом.
                {
                    scooter.Recharge();
                }
                #endregion

                #region Оператор as.
                CargoTruck truck = transport as CargoTruck;//выполняет мягкое ссылочное приведение типов. Если объект несовместим, операция не выбрасывает искл, а возвращ null.
                if (truck != null)
                {
                    truck.UnloadCargo();
                }
                #endregion
            }
            #endregion
        }
    }
}
