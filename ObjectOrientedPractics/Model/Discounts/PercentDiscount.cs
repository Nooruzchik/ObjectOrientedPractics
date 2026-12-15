using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model.Discounts
{
    public class PercentDiscount : IDiscount, IComparable<PercentDiscount>
    {
        private Category _category;
        private int _percent;
        private double _totalSpent;

        public Category Category
        {
            get { return _category; }
        }

        /// <summary>
        /// Текущий процент скидки.
        /// </summary>
        public int Percent
        {
            get { return _percent; }
        }

        public PercentDiscount(Category category)
        {
            _category = category;
            _percent = 1;
            _totalSpent = 0;
        }

        public string Info
        {
            get
            {
                return "Процентная «" + Category + "» - " + Percent + "%";
            }
        }

        /// <summary>
        /// метод считает общую стоимость товаров ТОЛЬКО нужной категории.
        /// </summary>
        private double GetTotalCostForCategory(List<Item> items)
        { 
            double totalCost = 0;

            if (items == null)
            {
                return 0;
            }

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Category == _category)
                {
                    totalCost += items[i].Cost;
                }
            }

            return totalCost;
        }

        public double Calculate(List<Item> items)
        {
            double categoryCost = GetTotalCostForCategory(items);

            if (categoryCost == 0)
            {
                return 0;
            }

            double discount = categoryCost * _percent / 100.0;
            
            return discount;
        }

        public double Apply(List<Item> items)
        {
            return Calculate(items);
        }

        public void Update(List<Item> items) 
        {
            double categoryCost = GetTotalCostForCategory(items);     
            
            if (categoryCost == 0)
            {
                return; // если покупок нашей категории не было, ничего не делаем
            }

            _totalSpent += categoryCost;

            int newPercent = 1 + (int)(_totalSpent / 1000);

            if (newPercent > 10)
            {
                _percent = 10;
            }
            else
            {
                _percent = newPercent;
            }
        }

        /// Сравнивает две процентные скидки по текущему проценту
        public int CompareTo(PercentDiscount other)
        {
            if (other is null)
            {
                return 1;
            }

            return this.Percent.CompareTo(other.Percent);
        }
    }
}
