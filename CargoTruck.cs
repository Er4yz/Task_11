using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11.Services
{
    public class CargoTruck : Transport
    {
        #region Доп.члены
        public double MaxCargoTons { get; set; }//макс.вес грузовика
        public bool HasTrailer { get; set; }//есть ли прицеп
        #endregion

        #region Конструктор
        public CargoTruck(string id, double mileage, double maxCargoTons, bool hasTrailer) : base(id, mileage)
        {
            this.MaxCargoTons = maxCargoTons;
            this.HasTrailer = hasTrailer;
        }
        #endregion

        #region Методы
        /// <summary>
        /// Переопределяет метод: вызывает base.DisplayInfo() и дописывает статус прицепа и грузоподъёмность.
        /// </summary>
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Статус прицепа: {HasTrailer}.\nСтатус грузоподъемности: {MaxCargoTons}.");
        }
        /// <summary>
        /// Выгрузка кузова.
        /// </summary>
        public void UnloadCargo()
        {
            Console.WriteLine("Вызов кузова...");
        }
        #endregion
    }
}
