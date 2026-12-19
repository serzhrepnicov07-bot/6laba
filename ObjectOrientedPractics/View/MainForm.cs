using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.View.Tabs;

namespace ObjectOrientedPractics
{
    /// <summary>
    /// Главное окно приложения.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Хранилище данных магазина.
        /// </summary>
        private Store _store = new Store();

        /// <summary>
        /// Создаёт экземпляр класса <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();


            itemsTab1.Items = _store.Items;
            customerTab1.Customers = _store.Customers;
            ordersTab1.Customers = _store.Customers;

            cartsTab1.Items = _store.Items;
            cartsTab1.Customers = _store.Customers;

        }

        /// <summary>
        /// Обновляет данные на вкладках Carts и Orders при переключении.
        /// </summary>
        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TabControl.SelectedTab == CartsTabPage)
            {
                foreach (Control c in CartsTabPage.Controls)
                {
                    if (c is CartsTab cartsTab)
                    {
                        cartsTab.Items = _store.Items;
                        cartsTab.Customers = _store.Customers;
                        cartsTab.RefreshData();
                    }
                }
            }
            else if (TabControl.SelectedTab == OrdersTabPage)
            {
                ordersTab1.Customers = _store.Customers;
                ordersTab1.UpdateOrders();
            }
        }

        private void itemsTab1_Load(object sender, EventArgs e)
        {

        }
    }
}