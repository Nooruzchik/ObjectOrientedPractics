using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model.Orders
{
    public class Order : IEquatable<Order>
    {
        /// <summary>
        /// Уникальный идентификатор заказа.
        /// </summary>
        private readonly int _id;

        /// <summary>
        /// Дата создания заказа.
        /// </summary>
        private readonly DateTime _creationDate;

        /// <summary>
        /// Адрес доставки заказа.
        /// </summary>
        private Address _deliveryAddress;

        /// <summary>
        /// Список товаров в заказе.
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Статус заказа.
        /// </summary>
        private OrderStatus _status;

        public double DiscountAmount { get; set; }

        /// <summary>
        /// Возвращает уникальный идентификатор заказа.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Возвращает дату создания заказа.
        /// </summary>
        public DateTime CreationDate
        {
            get { return _creationDate; }
        }

        /// <summary>
        /// Возвращает и задаёт адрес доставки заказа.
        /// </summary>
        public Address DeliveryAddress
        {
            get { return _deliveryAddress; }
            set { _deliveryAddress = value; }
        }

        /// <summary>
        /// Возвращает и задаёт список товаров в заказе.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
            set { _items = value; }
        }

        /// <summary>
        /// Возвращает и задаёт статус заказа.
        /// </summary>
        public OrderStatus Status
        {
            get { return _status; }
            set { _status = value; }
        }

        /// <summary>
        /// Возвращает общую стоимость всех товаров в заказе.
        /// </summary>
        public double TotalCost
        {
            get
            {
                if (_items == null)
                {
                    return 0.0;
                }

                double total = 0.0;
                for (int i = 0; i < _items.Count; i++)
                {
                    total += _items[i].Cost;
                }
                return total;
            }
        }

        /// <summary>
        /// Возвращает итоговую стоимость заказа с учетом скидки.
        /// </summary>
        public double Total
        {
            get
            {
                return TotalCost - DiscountAmount;
            }
        }

        public Order() { }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Order"/>.
        /// </summary>
        /// <param name="deliveryAddress">Адрес доставки.</param>
        /// <param name="items">Список товаров для заказа.</param>
        public Order(Address deliveryAddress, List<Item> items)
        {
            _id = IdGenerator.GetNextId();
            _creationDate = DateTime.Now;
            _deliveryAddress = deliveryAddress;
            _status = OrderStatus.New;

            _items = new List<Item>();

            if (items != null)
            {
                _items.AddRange(items);
            }
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return Equals(obj as Order);
        }

        /// <summary>
        /// Сравнивает два заказа по идентификатору.
        /// </summary>
        /// <param name="other">Другой заказ.</param>
        /// <returns>True, если Id совпадают.</returns>
        public bool Equals(Order other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return this.Id == other.Id;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return HashCode.Combine(Id);
        }

        /// <summary>
        /// Сравнивает два заказа на равенство.
        /// </summary>
        public static bool operator ==(Order left, Order right)
        {
            return EqualityComparer<Order>.Default.Equals(left, right);
        }

        /// <summary>
        /// Сравнивает два заказа на неравенство.
        /// </summary>
        public static bool operator !=(Order left, Order right)
        {
            return !(left == right);
        }
    }
}
