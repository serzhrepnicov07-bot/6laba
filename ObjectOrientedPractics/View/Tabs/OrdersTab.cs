using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Элемент управления для отображения всех заказов.
    /// </summary>
    public partial class OrdersTab : UserControl
    {
        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers;

        /// <summary>
        /// Общий список всех заказов.
        /// </summary>
        private List<Order> _orders = new List<Order>();

        /// <summary>
        /// Текущий выбранный заказ.
        /// </summary>
        private Order _currentOrder;

        /// <summary>
        /// Текущий выбранный приоритетный заказ.
        /// </summary>
        private PriorityOrder _selectedPriorityOrder;

        /// <summary>
        /// Возвращает и задаёт список покупателей.
        /// </summary>
        public List<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value;
                UpdateOrders();
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="OrdersTab"/>.
        /// </summary>
        public OrdersTab()
        {
            InitializeComponent();

            DeliveryTimeLabel.Visible = false;
            DeliveryTimeComboBox.Visible = false;

            DeliveryTimeComboBox.Items.AddRange(new object[] {
                "9:00 – 11:00", "11:00 – 13:00", "13:00 – 15:00",
                "15:00 – 17:00", "17:00 – 19:00", "19:00 – 21:00"
            });

            addressControl1.Enabled = false;

            OrdersDataGridView.AllowUserToAddRows = false;
            OrdersDataGridView.ReadOnly = true;
            OrdersDataGridView.MultiSelect = false;
            OrdersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            OrdersDataGridView.RowHeadersVisible = false;
            OrdersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
            {
                StatusComboBox.Items.Add(status);
            }
            OrdersDataGridView.SelectionChanged += OrdersDataGridView_SelectionChanged;
            StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;
        }

        /// <summary>
        /// Обновляет список заказов и таблицу.
        /// </summary>
        public void UpdateOrders()
        {
            _orders.Clear();
            if (_customers != null)
            {
                foreach (var c in _customers)
                    foreach (var o in c.Orders)
                        _orders.Add(o);
            }

            OrdersDataGridView.Rows.Clear();
            foreach (var o in _orders)
            {
                string name = "";
                foreach (var c in _customers)
                    if (c.Orders.Contains(o)) { name = c.FullName; break; }

                string address = $"{o.Address.Index}, {o.Address.Country}, {o.Address.City}";

                OrdersDataGridView.Rows.Add(o.Id, o.Date.ToString("g"),
                    name, address, o.Amount.ToString("N2"),
                    o.Status, o.Total.ToString("N2"));
            }
        }

        /// <summary>
        /// Обрабатывает изменение выбранного заказа в таблице.
        /// </summary>
        private void OrdersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (OrdersDataGridView.SelectedRows.Count == 0)
            {
                ClearOrderInfo();
                return;
            }

            int idx = OrdersDataGridView.SelectedRows[0].Index;
            if (idx >= 0 && idx < _orders.Count)
            {
                _currentOrder = _orders[idx];

                if (_currentOrder is PriorityOrder priorityOrder)
                {
                    _selectedPriorityOrder = priorityOrder;
                    DeliveryTimeLabel.Visible = true;
                    DeliveryTimeComboBox.Visible = true;
                    DeliveryTimeComboBox.SelectedItem = priorityOrder.DesiredTime;
                }
                else
                {
                    _selectedPriorityOrder = null;
                    DeliveryTimeLabel.Visible = false;
                    DeliveryTimeComboBox.Visible = false;
                }

                FillOrderInfo(_currentOrder);
            }
        }

        /// <summary>
        /// Заполняет поля данными выбранного заказа.
        /// </summary>
        /// <param name="order">Заказ.</param>
        private void FillOrderInfo(Order order)
        {
            IdTextBox.Text = order.Id.ToString();
            CreatedTextBox.Text = order.Date.ToString("g");
            StatusComboBox.SelectedItem = order.Status;
            addressControl1.Address = order.Address;

            OrderItemsListBox.Items.Clear();
            if (order.Items != null)
            {
                foreach (var item in order.Items)
                {
                    OrderItemsListBox.Items.Add(item.Name);
                }
            }

            AmountLabel.Text = order.Total.ToString("N2");
        }

        /// <summary>
        /// Очищает поля ввода.
        /// </summary>
        private void ClearOrderInfo()
        {
            IdTextBox.Clear();
            CreatedTextBox.Clear();
            StatusComboBox.SelectedIndex = -1;
            addressControl1.Address = new Address();
            OrderItemsListBox.Items.Clear();
            AmountLabel.Text = "0,00";

            DeliveryTimeLabel.Visible = false;
            DeliveryTimeComboBox.Visible = false;

            _currentOrder = null;
            _selectedPriorityOrder = null;
        }

        /// <summary>
        /// Обрабатывает изменение статуса выбранного заказа в ComboBox.
        /// </summary>
        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentOrder != null && StatusComboBox.SelectedIndex != -1)
            {
                _currentOrder.Status = (OrderStatus)StatusComboBox.SelectedItem;
                OrdersDataGridView.Rows[OrdersDataGridView.SelectedRows[0].Index].Cells[5].Value = _currentOrder.Status;
            }
        }

        /// <summary>
        /// Обрабатывает изменение времени доставки в ComboBox.
        /// </summary>
        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_selectedPriorityOrder != null && DeliveryTimeComboBox.SelectedItem != null)
            {
                _selectedPriorityOrder.DesiredTime = DeliveryTimeComboBox.SelectedItem.ToString();
            }
        }
    }
}