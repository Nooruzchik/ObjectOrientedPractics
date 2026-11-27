using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.View.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class OrderTab : UserControl
    {
        /// <summary>
        /// Список всех покупателей
        /// </summary>
        private BindingList<Customer> _customers;

        /// <summary>
        /// Общий список всех заказов (для удобства поиска)
        /// </summary>
        private List<Order> _allOrders = new List<Order>();

        /// <summary>
        /// Текущий выбранный заказ
        /// </summary>
        private Order _currentOrder;

        /// <summary>
        /// Текущий выбранный приоритетный заказ (если выбранный заказ является приоритетным)
        /// </summary>
        private PriorityOrder _selectedPriorityOrder;

        public BindingList<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value;
                UpdateOrders();
            }
        }

        public OrderTab()
        {
            InitializeComponent();

            // Инициализация ComboBox статусами
            StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));

            // Блокировка редактирования таблицы
            OrdersDataGridView.AllowUserToAddRows = false;
            OrdersDataGridView.AllowUserToDeleteRows = false;
            OrdersDataGridView.AllowUserToResizeRows = false;
            OrdersDataGridView.ReadOnly = true;
            OrdersDataGridView.MultiSelect = false;
            OrdersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            DeliveryTimeComboBox.DataSource = Enum.GetValues(typeof(DeliveryTime));
            DeliveryTimeComboBox.Visible = false; // скрываем comboBox
            priorityOptionsPanel.Visible = false; // Скрываем всю панель

            // Запрет сортировки по клику (чтобы индексы не путались)
            foreach (DataGridViewColumn column in OrdersDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        public void UpdateOrders()
        {
            OrdersDataGridView.Rows.Clear();
            _allOrders.Clear();

            if (_customers == null)
            {
                return;
            }

            for (int i = 0; i < _customers.Count; i++)
            {
                // заказы текущего покупателя
                List<Order> customerOrders = _customers[i].Orders;

                for (int j = 0; j < customerOrders.Count; j++)
                {
                    Order order = customerOrders[j];

                    // Собираем адрес в одну строку для таблицы
                    string addressStr = $"{order.DeliveryAddress.Country}, {order.DeliveryAddress.City}, " +
                                       $"{order.DeliveryAddress.Street}, {order.DeliveryAddress.Building}";

                    _allOrders.Add(order);

                    OrdersDataGridView.Rows.Add(order.Id, order.CreationDate.ToString("g"),
                        _customers[i].FullName, addressStr, order.TotalCost.ToString("C2"),
                         order.DiscountAmount, order.Total, order.Status);
                }
            }
        }

        private void ClearOrderInfo()
        {
            _currentOrder = null;
            _selectedPriorityOrder = null;
            IdTextBox.Clear();
            CreatedTextBox.Clear();
            StatusComboBox.SelectedIndex = -1;
            addressControl1.Address = new Address();
            OrderItemsListBox.DataSource = null;
            PriceLabel.Text = "0,00";

            DeliveryTimeComboBox.Visible = false;
            priorityOptionsPanel.Visible = false;
        }

        public void RefreshData()
        {
            UpdateOrders();
            if (OrdersDataGridView.Rows.Count == 0)
            {
                ClearOrderInfo();
            }
        }

        /// <summary>
        /// Срабатывает при клике на строку в таблице.
        /// </summary>
        private void OrdersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (OrdersDataGridView.SelectedRows.Count == 0)
            {
                ClearOrderInfo();
                return;
            }

            int rowIndex = OrdersDataGridView.SelectedRows[0].Index;

            if (rowIndex < 0 || rowIndex >= _allOrders.Count)
            {
                ClearOrderInfo();
                return;
            }

            _currentOrder = _allOrders[rowIndex];

            // Проверяем, является ли заказ приоритетным
            _selectedPriorityOrder = _currentOrder as PriorityOrder;

            // Заполняем правую панель
            IdTextBox.Text = _currentOrder.Id.ToString();
            CreatedTextBox.Text = _currentOrder.CreationDate.ToString("g");
            StatusComboBox.SelectedItem = _currentOrder.Status;
            addressControl1.Address = _currentOrder.DeliveryAddress;

            OrderItemsListBox.DataSource = null;
            OrderItemsListBox.DataSource = _currentOrder.Items;
            OrderItemsListBox.DisplayMember = nameof(Item.Name);

            // цены
            PriceLabel.Text = _currentOrder.TotalCost.ToString("C2");
            TotalLabel.Text = _currentOrder.Total.ToString("C2");

            // Показываем или скрываем панель
            if (_selectedPriorityOrder != null)
            {
                DeliveryTimeComboBox.Visible = true;
                priorityOptionsPanel.Visible = true;
                DeliveryTimeComboBox.SelectedItem = _selectedPriorityOrder.DeliveryTime;
            }
            else
            {
                DeliveryTimeComboBox.Visible = false;
                priorityOptionsPanel.Visible = false;
            }
        }

        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentOrder == null || StatusComboBox.SelectedItem == null)
            {
                return;
            }

            _currentOrder.Status = (OrderStatus)StatusComboBox.SelectedItem;

            if (OrdersDataGridView.SelectedRows.Count > 0)
            {
                int rowIndex = OrdersDataGridView.SelectedRows[0].Index;
                OrdersDataGridView.Rows[rowIndex].Cells[7].Value = _currentOrder.Status;
            }
        }

        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_selectedPriorityOrder != null && DeliveryTimeComboBox.SelectedItem is DeliveryTime selectedTime)
            {
                _selectedPriorityOrder.DeliveryTime = selectedTime;
            }
        }
    }
}
