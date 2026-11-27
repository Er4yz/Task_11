using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11.Services
{
    public class Transport
    {
        #region Поля
        protected string TransportId; //номер
        protected int CurrentSpeed; //текущая скорость движения
        private double _mileageKm;//общий пробег
        #endregion

        #region Св-ва
        // => -- лямбда-оператор, который возвращает это в это, а так же сокращение методов, свойств и конструкторов.
        public string ID => TransportId;
        public double Mileage => _mileageKm;
        public int Speed { get => CurrentSpeed; set => CurrentSpeed = Math.Max(0, value); }
        #endregion

        #region Конструктор
        /// <summary>
        /// Инициализирует идентификатор и базовый пробег.
        /// </summary>
        /// <param name="id">имя</param>
        /// <param name="mileage">пробег</param>
        public Transport(string id, double mileage)
        {
            this.TransportId = id;
            this._mileageKm = mileage;
        }
        #endregion

        #region Методы
        /// <summary>
        /// Увеличивает общий пробег и выводит базовый отчет о перемещении.
        /// </summary>
        /// <param name="distanceKm">дистанция в км</param>
        public virtual void Move(double distanceKm)
        {
            _mileageKm += distanceKm;
            Console.WriteLine($"Перемещение: {distanceKm}.");
        }

        /// <summary>
        /// Выводит сводку по ID, скорости и пробегу.
        /// </summary>
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID = {ID}");
            Console.WriteLine($"Mileage = {Mileage}");
            Console.WriteLine($"Speed = {Speed}");
        }
        #endregion
    }
}
