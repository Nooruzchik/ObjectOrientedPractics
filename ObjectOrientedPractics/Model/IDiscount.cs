using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    public interface IDiscount
    {
        /// <summary>
        /// Возвращает название скидки и её текущее состояние
        /// </summary>
        string Info { get; }

        /// <summary>
        /// Рассчитывает размер скидки для указанного списка товаров
        /// </summary>
        /// <param name="items">Список товаров (корзина).</param>
        /// <returns>Размер скидки в рублях.</returns>
        double Calculate(List<Item> items);

        /// <summary>
        /// Применяет скидку к указанному списку товаров
        /// </summary>
        /// <param name="items">Список товаров (корзина).</param>
        /// <returns>Размер применённой скидки в рублях.</returns>
        double Apply(List<Item> items);

        /// <summary>
        /// Обновляет состояние скидки (начисляет баллы/проценты) после покупки
        /// </summary>
        /// <param name="items">Список товаров (корзина).</param>
        void Update(List<Item> items);
    }
}
