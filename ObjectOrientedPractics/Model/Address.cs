using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные об адресе доставки.
    /// </summary>
    public class Address : ICloneable, IEquatable<Address>
    {
        /// <summary>
        /// Почтовый индекс. Шестизначное число.
        /// </summary>
        private int _index;

        /// <summary>
        /// Страна или регион. Не более 50 символов.
        /// </summary>
        private string _country;

        /// <summary>
        /// Город (населённый пункт). Не более 50 символов.
        /// </summary>
        private string _city;

        /// <summary>
        /// Улица. Не более 100 символов.
        /// </summary>
        private string _street;

        /// <summary>
        /// Номер дома. Не более 10 символов.
        /// </summary>
        private string _building;

        /// <summary>
        /// Номер квартиры или помещения. Не более 10 символов.
        /// </summary>
        private string _apartment;

        public event EventHandler<EventArgs> AddressChanged;

        /// <summary>
        /// Возвращает и задаёт почтовый индекс. Шестизначное число.
        /// </summary>
        public int Index
        {
            get { return _index; }
            set
            {
                if (value < 100000 || value > 999999)
                {
                    throw new ArgumentException(
                        "Index должен быть шестизначным числом (от 100000 до 999999).");
                }

                if (_index != value) 
                {
                    _index = value;
                    
                    if (AddressChanged != null)
                    {
                        AddressChanged.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        /// <summary>
        /// Возвращает и задаёт страну или регион. Не более 50 символов.
        /// </summary>
        public string Country
        {
            get { return _country; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(Country));
                _country = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт город (населённый пункт). Не более 50 символов.
        /// </summary>
        public string City
        {
            get { return _city; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(City));

                if (_city != value)
                {
                    _city = value;

                    if (AddressChanged != null)
                    {
                        AddressChanged.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        /// <summary>
        /// Возвращает и задаёт улицу. Не более 100 символов.
        /// </summary>
        public string Street
        {
            get { return _street; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 100, nameof(Street));

                if (_street != value)
                {
                    _street = value;

                    if (AddressChanged != null)
                    {
                        AddressChanged.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        /// <summary>
        /// Возвращает и задаёт номер дома. Не более 10 символов.
        /// </summary>
        public string Building
        {
            get { return _building; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Building));

                if (_building != value)
                {
                    _building = value;

                    if (AddressChanged != null)
                    {
                        AddressChanged.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        /// <summary>
        /// Возвращает и задаёт номер квартиры или помещения. Не более 10 символов.
        /// </summary>
        public string Apartment
        {
            get { return _apartment; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Apartment));

                if (_apartment != value)
                {
                    _apartment = value;

                    if (AddressChanged != null)
                    {
                        AddressChanged.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Address"/> с пустыми значениями.
        /// </summary>
        public Address()
        {
            Index = 100000;
            Country = "";
            City = "";
            Street = "";
            Building = "";
            Apartment = "";
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Address"/>.
        /// </summary>
        /// <param name="index">Почтовый индекс. Шестизначное число.</param>
        /// <param name="country">Страна или регион. Не более 50 символов.</param>
        /// <param name="city">Город (населённый пункт). Не более 50 символов.</param>
        /// <param name="street">Улица. Не более 100 символов.</param>
        /// <param name="building">Номер дома. Не более 10 символов.</param>
        /// <param name="apartment">Номер квартиры или помещения. Не более 10 символов.</param>
        public Address(int index, string country, string city,
                       string street, string building, string apartment)
        {
            Index = index;
            Country = country;
            City = city;
            Street = street;
            Building = building;
            Apartment = apartment;
        }

        /// <summary>
        /// Создаёт копию адреса.
        /// </summary>
        /// <returns>Новый объект <see cref="Address"/> с теми же значениями полей.</returns>
        public object Clone()
        {
            return new Address(this.Index, this.Country, this.City, this.Street, this.Building, this.Apartment);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Address);
        }

        /// Сравнивает два адреса по всем полям
        public bool Equals(Address other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other)) 
            {
                return true;
            }

            return this.Index == other.Index
            && this.Country == other.Country
            && this.City == other.City
            && this.Street == other.Street
            && this.Building == other.Building
            && this.Apartment == other.Apartment;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Index, Country, City, Street, Building, Apartment);
        }

        /// Сравнивает два адреса на равенство
        public static bool operator ==(Address left, Address right)
        {
            return EqualityComparer<Address>.Default.Equals(left, right);
        }

        /// Сравнивает два адреса на неравенство.
        public static bool operator !=(Address left, Address right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"{Country}: {City}: {Index}";
        }
    }
}
