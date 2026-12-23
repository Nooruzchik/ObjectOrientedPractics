using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ObjectOrientedPractics.Model
{
    public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
    {
        /// <summary>
        /// id.
        /// </summary>
        private readonly int _id;

        /// <summary>
        /// имя.
        /// </summary>
        private string _name;

        /// <summary>
        /// информация.
        /// </summary>
        private string _info;

        /// <summary>
        /// стоимость.
        /// </summary>
        private double _cost;

        /// <summary>
        /// возвращает id.
        /// </summary>
        public int Id { get { return _id; } }

        /// <summary>
        /// Возвращает и задаёт категорию товара.
        /// </summary>
        public Category Category { get; set; }

        public event EventHandler<EventArgs> NameChanged;

        public event EventHandler<EventArgs> CostChanged;

        public event EventHandler<EventArgs> InfoChanged;

        /// <summary>
        /// возвращает и задает имя.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Name));
                if (_name != value)
                {
                    _name = value;
                    
                    if (NameChanged != null)
                    {
                        NameChanged.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        /// <summary>
        /// возвращает и задает информацию.
        /// </summary>
        public string Info
        {
            get { return _info; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 1000, nameof(Info));
                
                if (_info != value)
                {
                    _info = value;

                    if (InfoChanged != null)
                    {
                        InfoChanged.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }


        /// <summary>
        /// возвращает и задает стоимость.
        /// </summary>
        public double Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0 || value > 100000)
                {
                    throw new ArgumentException("Цена товара может быть от 0 до 100000");
                }

                if (_cost != value)
                {
                    _cost = value;

                    if (CostChanged  != null)
                    {
                        CostChanged.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }


        /// <summary>
        /// сохдает экземпляр <see cref="Item"/>
        /// </summary>
        public Item()
        {
            _id = IdGenerator.GetNextId();
        }

        /// <summary>
        /// создает экемпляр <see cref="Item"/>
        /// </summary>
        /// <param name="name"></param>
        /// <param name="info"></param>
        /// <param name="cost"></param>
        /// <param name="category">Категория товара.</param>
        public Item(string name, string info, double cost, Category category)
        {
            Name = name;
            Info = info;
            Cost = cost;
            Category = category;
            _id = IdGenerator.GetNextId();
        }

        /// <summary>
        /// Приватный конструктор для клонирования с сохранение Id
        /// </summary>
        private Item(int id, string name, string info, double cost, Category category)
        {
            _id = id;
            Name = name;
            Info = info;
            Cost = cost;
            Category = category;
        }

        /// <summary>
        /// Создаёт копию товара
        /// </summary>
        /// <returns>Новый объект <see cref="Item"/> с теми же значениями полей и тем же Id.</returns>
        public object Clone()
        {
            return new Item(this.Id, this.Name, this.Info, this.Cost, this.Category);
        }

        /// <summary>
        /// Сравнивает два товара по id
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>True, если Id совпадают.</returns>
        public override bool Equals(object obj)
        {
            return Equals(obj as Item);
        }

        /// <summary>
        /// Сравнивает два товара по идентификатору.
        /// </summary>
        /// <param name="other">Другой товар.</param>
        /// <returns>True, если Id совпадают.</returns>
        public bool Equals(Item other)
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

        /// <summary>
        /// Возвращает хеш-код на основе идентификатора.
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(Id);
        }

        /// <summary>
        /// Сравнивает два товара на равенство.
        /// </summary>
        public static bool operator ==(Item left, Item right)
        {
            return EqualityComparer<Item>.Default.Equals(left, right);
        }

        /// <summary>
        /// Сравнивает два товара на неравенство.
        /// </summary>
        public static bool operator !=(Item left, Item right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Сравнивает два товара по стоимости.
        /// </summary>
        public int CompareTo(Item other)
        {
            if (other is null)
            {
                return 1;
            }

            return this.Cost.CompareTo(other.Cost);
        }

        public override string ToString()
        {
            return $"{Id}: {Name} - {Cost}руб";
        }
    }
}
