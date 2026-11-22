using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class DiscountsTab : UserControl
    {
        // Создаем объект скидки
        //private PointsDiscount _pointsDiscount;

        private PercentDiscount _percentDiscount;

        // тестовый список продуктов
        private List<Item> _testItems;

        public DiscountsTab()
        {
            InitializeComponent();

            // Инициализируем скидку
            //_pointsDiscount = new PointsDiscount();

            _percentDiscount = new PercentDiscount(Category.Clothing);

            // Создаем список товаров для теста
            _testItems = new List<Item>();

            _testItems.Add(new Item("Товар 1", "худи", 5000, Category.Clothing));
            _testItems.Add(new Item("Товар 2", "удлиннитель", 5000, Category.Electronics));
        }

        private void UpdateInfo()
        {
            infoLabel.Text = "Info: " + _percentDiscount.Info;

            double total = 0;

            for (int i = 0; i < _testItems.Count; i++)
            {
                total += _testItems[i].Cost;
            }

            productsAmountValueLabel.Text = total.ToString("F2"); // F2 - 2 знака после запятой

            // Сбрасываем скидку при обновлении экрана
            discountAmountValueLabel.Text = "0";
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            double discount = _percentDiscount.Calculate(_testItems);
            discountAmountValueLabel.Text = discount.ToString("F2");
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            double discount = _percentDiscount.Apply(_testItems);
            discountAmountValueLabel.Text = discount.ToString("F2");

            UpdateInfo();
            discountAmountValueLabel.Text = discount.ToString("F2"); // Возвращаем результат на экран
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            _percentDiscount.Update(_testItems);

            UpdateInfo();
        }
    }
}
