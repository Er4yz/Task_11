using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11.Services
{
    public class PublicBus : Transport
    {
        #region Доп.члены
        public int PassengerCapacity { get; set; }//макс.вместимость пассажиров
        public int CurrentPassengers { get; private set; }//текущее кол-во людей в салоне
        #endregion

        #region Конструктор
        /// <summary>
        /// Принимает параметры и первые два параметра (id, mileage) передает в base(id, mileage).
        /// </summary>
        /// <param name="id">имя</param>
        /// <param name="mileage">пробег</param>
        /// <param name="passengerCapacity">макс.вместимость пассажиров</param>
        public PublicBus(string id, double mileage, int passengerCapacity) : base(id, mileage)
        {
            this.CurrentPassengers = passengerCapacity;
        }
        #endregion

        #region Методы
        /// <summary>
        /// Производит посадку с контролем лимита вместимости.
        /// </summary>
        /// <param name="count">счетчик</param>
        public void BoardPassengers(int count)
        {
            if (CurrentPassengers + count <= PassengerCapacity)
            {
                CurrentPassengers += count;
            }
            else
            {
                Console.WriteLine("Места в автобусе недостаточно!");
            }
        }
        /// <summary>
        /// Переопределяет базовое движение: вызывает base.Move(distanceKm) и выводит сообщение.
        /// </summary>
        /// <param name="distanceKm"></param>
        public override void Move(double distanceKm)
        {
            Console.WriteLine("Автобус следует по городскому маршруту с остановками.");
            base.Move(distanceKm);
        }
        #endregion
    }
}
