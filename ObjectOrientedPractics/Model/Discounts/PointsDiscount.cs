using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model.Discounts
{
    public class PointsDiscount : IDiscount, IComparable<PointsDiscount>
    {
        /// <summary>
        /// Количество накопленных баллов
        /// </summary>
        private int _points;

        /// <summary>
        /// Количество накопленных баллов 
        /// </summary>
        public int Points
        {
            get
            {
                return _points;
            }
            private set
            {
                if (value >= 0)
                {
                    _points = value;
                }
            }
        }

        private double GetTotalCost(List<Item> items)
        {
            double totalCost = 0;

            if (items == null)
            {
                return 0;
            }

            for (int i = 0; i < items.Count; i++)
            {
                totalCost += items[i].Cost;
            }

            return totalCost;
        }

        /// <summary>
        /// Рассчитывает размер скидки (без списания баллов)
        /// </summary>
        public double Calculate(List<Item> items)
        {
            double totalCost = GetTotalCost(items);

            if (totalCost == 0)
            {
                return 0;
            }

            double maxDiscount = totalCost * 0.30;

            if (Points >= maxDiscount)
            {
                return maxDiscount;
            }
            else
            {
                return Points;
            }
        }

        /// <summary>
        /// Применяет скидку и списывает баллы
        /// </summary>
        public double Apply(List<Item> items)
        {
            double discount = Calculate(items);

            int pointsToSubtract = (int)discount;
            Points -= pointsToSubtract;

            return discount;
        }

        /// <summary>
        /// Начисляет новые баллы после покупки
        /// </summary>
        public void Update(List<Item> items)
        {
            double totalCost = GetTotalCost(items);

            if (totalCost == 0)
            {
                return;
            }

            double pointsToAdd = totalCost * 0.10;

            int roundedPointsToAdd = (int)Math.Ceiling(pointsToAdd);

            Points += roundedPointsToAdd;
        }

        public string Info
        {
            get
            {
                return "Накопительная - " + Points + "баллов";
            }
        }

        /// Сравнивает две накопительные скидки по количеству баллов
        public int CompareTo(PointsDiscount other)
        {
            if (other is null)
            {
                return 1;
            }

            return this.Points.CompareTo(other.Points);
        }
    }
}
