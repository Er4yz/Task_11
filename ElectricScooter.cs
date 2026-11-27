using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11.Services
{
    sealed class ElectricScooter : Transport //компилятор выдал ошибку: "Transport": не может быть производным от запечатанного типа "ElectricScooter".
    {
        #region Доп.члены
        private int _batteryPercent;//заряд аккумулятора от 0-100%
        #endregion

        #region Конструктор
        public ElectricScooter(string id, double mileage, int batteryPercent) : base(id, mileage)
        {
            this._batteryPercent = batteryPercent;
        }
        #endregion

        #region Методы
        /// <summary>
        /// Восстанавливает заряд батареи до 100%
        /// </summary>
        public void Recharge()
        {
            if (_batteryPercent <= 0)
            {
                _batteryPercent = 100;
            }
        }
        /// <summary>
        /// Переопределяет метод: проверяет заряд. Если заряда недостаточно, то движение блокируется; При успехе расходует заряд и вызывает base.Move(distanceKm).
        /// </summary>
        /// <param name="distanceKm">дистанция в км</param>
        public override void Move(double distanceKm)
        {
            int MinusBattery = (int)distanceKm * 2;
            if (_batteryPercent >= MinusBattery)
            {
                _batteryPercent -= MinusBattery;
                base.Move(distanceKm);
            }
            else
            {
                Console.WriteLine("Заряда недостаточно. Движение заблокировано!");
            }
        }
        #endregion
    }
}
