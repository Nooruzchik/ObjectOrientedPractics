using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.View.Tabs;
using System.Windows.Forms;

namespace ObjectOrientedPractics
{
    public partial class MainForm : Form
    {
        /// <summary>
        /// Хранит данные о товарах и покупателях.
        /// </summary>
        private Store _store = new Store();
        public MainForm()
        {
            InitializeComponent();
            _store = new Store();

            // Передаём данные из Store вкладкам
            itemTab1.Items = _store.Items;
            customerTab1.Customers = _store.Customers;

            // Передаем данные в вкладку CartTab
            cartsTab1.Items = _store.Items;
            cartsTab1.Customers = _store.Customers;

            orderTab1.Customers = _store.Customers;

            // Подписка на событие изменения товаров
            itemTab1.ItemsChanged += ItemTab_ItemsChanged;
        }

        private void ItemTab_ItemsChanged(object sender, EventArgs e)
        {
            cartsTab1.RefreshData();
            orderTab1.RefreshData();
        }
    }
}
