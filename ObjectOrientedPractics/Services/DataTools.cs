using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Services
{
    public class DataTools
    {

        public static bool IsCostGreaterThan5000(Item item)
        {
            return item.Cost > 5000;
        }

        public static bool IsElectronics(Item item)
        {
            return item.Category == Category.Electronics;
        }

        /// <summary>
        /// Фильтрует список товаров по заданному критерию.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <param name="filter">Делегат критерия фильтрации.</param>
        /// <returns>Новый список товаров, удовлетворяющих критерию.</returns>
        public static List<Item> Filter(IEnumerable<Item> items, Func<Item, bool> filter)
        {
            var result = new List<Item>();

            foreach (var item in items)
            {
                if (item != null && filter(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        /// <summary>
        /// Сортирует список товаров с помощью внешнего делегата-стратегии.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <param name="sorter">Делегат, принимающий список и возвращающий упорядоченный список.</param>
        /// <returns>Новый упорядоченный список товаров.</returns>
        public static List<Item> Sort(IEnumerable<Item> items, Func<IEnumerable<Item>, List<Item>> sorter)
        {
            if (sorter == null)
            {
                throw new ArgumentNullException(nameof(sorter));
            }

            return sorter(items);
        }

        /// <summary>
        /// Сортирует товары по имени.
        /// </summary>
        public static List<Item> SortByName(IEnumerable<Item> items)
        {
            return SortInternal(items,
                (x, y) => string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase) < 0);
        }

        /// <summary>
        /// Сортирует товары по возрастанию стоимости.
        /// </summary>
        public static List<Item> SortByCostAscending(IEnumerable<Item> items)
        {
            return SortInternal(items, (x, y) => x.Cost < y.Cost);
        }

        /// <summary>
        /// Сортирует товары по убыванию стоимости.
        /// </summary>
        public static List<Item> SortByCostDescending(IEnumerable<Item> items)
        {
            return SortInternal(items, (x, y) => x.Cost > y.Cost);
        }

        /// <summary>
        /// Внутренний метод сортировки по заданному критерию сравнения.
        /// Возвращает новый список, не изменяя исходный.
        /// </summary>
        private static List<Item> SortInternal(IEnumerable<Item> items, Func<Item, Item, bool> shouldSwap)
        {
            var result = new List<Item>();

            foreach (var item in items)
            {
                if (item != null)
                {
                    result.Add(item);
                }
            }

            // Ручная сортировка (пузырьком), без LINQ.
            for (int i = 0; i < result.Count; i++)
            {
                for (int j = 1; j < result.Count; j++)
                {
                    if (shouldSwap(result[j], result[j - 1]))
                    {
                        Item temp = result[j];
                        result[j] = result[j - 1];
                        result[j - 1] = temp;
                    }
                }
            }

            return result;
        }
    }
}
