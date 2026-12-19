using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Пользовательский элемент управления для работы с товарами.
    /// </summary>
    public partial class ItemsTab : UserControl
    {
        /// <summary>
        /// Список товаров.
        /// </summary>
        private List<Item> _items = new List<Item>();

        /// <summary>
        /// Текущий выбранный товар.
        /// </summary>
        private Item _currentItem;

        /// <summary>
        /// Список отображаемых товаров с учетом поиска и сортировки.
        /// </summary>
        private List<Item> _displayedItems = new List<Item>();

        /// <summary>
        /// Флаг, предотвращающий рекурсивные вызовы обработчиков.
        /// </summary>
        private bool _isUpdating;

        /// <summary>
        /// Возвращает и задаёт список товаров.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
            set
            {
                _items = value;
                if (_items != null)
                {
                    ApplyFilterAndSort();
                }
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="ItemsTab"/>.
        /// </summary>
        public ItemsTab()
        {
            InitializeComponent();
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                CategoryComboBox.Items.Add(category);
            }
            CategoryComboBox.SelectedIndex = 0;
            OrderByComboBox.Items.Clear();
            //Варианты сортировки
            OrderByComboBox.Items.Add("Name");
            OrderByComboBox.Items.Add("Cost (Ascending)");
            OrderByComboBox.Items.Add("Cost (Descending)");
            OrderByComboBox.SelectedIndex = 0;
        }

        /// <summary>
        /// Обновляет содержимое ListBox.
        /// </summary>
        private void UpdateItemsListBox()
        {
            ItemsListBox.Items.Clear();
            if (_items == null) return;

            foreach (var item in _items)
            {
                ItemsListBox.Items.Add(item.Name);
            }
        }

        /// <summary>
        /// Обновляет название текущего товара в списке.
        /// </summary>
        private void UpdateItemInfo()
        {
            if (_currentItem == null || ItemsListBox.SelectedIndex == -1) return;
            ItemsListBox.Items[ItemsListBox.SelectedIndex] = _currentItem.Name;
        }

        /// <summary>
        /// Очищает поля ввода.
        /// </summary>
        private void ClearItemInfo()
        {
            _isUpdating = true;

            IdTextBox.Clear();
            CostTextBox.Clear();
            NameTextBox.Clear();
            DescriptionTextBox.Clear();
            CategoryComboBox.SelectedIndex = 0;

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            DescriptionTextBox.BackColor = Color.White;

            _isUpdating = false;
        }

        private void ApplyFilterAndSort()
        {
            if (_items == null) return;

            List<Item> filtered = _items;
            string searchText = FindTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = DataTools.Filter(_items, item =>
                    item.Name != null && item.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            Func<Item, Item, bool> compareFunc = DataTools.CompareByName;

            switch (OrderByComboBox.SelectedIndex)
            {
                case 1:
                    compareFunc = DataTools.CompareByCostAscending;
                    break;
                case 2:
                    compareFunc = DataTools.CompareByCostDescending;
                    break;
                default:
                    compareFunc = DataTools.CompareByName;
                    break;
            }

            _displayedItems = DataTools.Sort(filtered, compareFunc);

            ItemsListBox.SelectedIndexChanged -= ItemsListBox_SelectedIndexChanged;
            ItemsListBox.Items.Clear();

            foreach (var item in _displayedItems)
            {
                ItemsListBox.Items.Add(item.Name);
            }

            if (_currentItem != null && _displayedItems.Contains(_currentItem))
            {
                ItemsListBox.SelectedIndex = _displayedItems.IndexOf(_currentItem);
                FillItemInfo(_currentItem);
            }
            else
            {
                ItemsListBox.SelectedIndex = -1;
                ClearItemInfo();
            }

            ItemsListBox.SelectedIndexChanged += ItemsListBox_SelectedIndexChanged;
        }

        /// <summary>
        /// Заполняет поля данными выбранного товара.
        /// </summary>
        /// <param name="item">Товар.</param>
        private void FillItemInfo(Item item)
        {
            _isUpdating = true;

            IdTextBox.Text = item.Id.ToString();
            CostTextBox.Text = item.Cost.ToString();
            NameTextBox.Text = item.Name;
            DescriptionTextBox.Text = item.Info;
            CategoryComboBox.SelectedItem = item.Category;

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            DescriptionTextBox.BackColor = Color.White;

            _isUpdating = false;
        }

        /// <summary>
        /// Обрабатывает изменение выбранного товара в списке.
        /// </summary>
        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex == -1)
            {
                _currentItem = null;
                ClearItemInfo();
                return;
            }

            _currentItem = _displayedItems[ItemsListBox.SelectedIndex];
            FillItemInfo(_currentItem);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки Add. Создаёт новый товар из введённых данных.
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                return;
            }

            double cost = 0;
            double.TryParse(CostTextBox.Text, out cost);

            Category cat = Category.Dairy;
            if (CategoryComboBox.SelectedItem != null)
            {
                cat = (Category)CategoryComboBox.SelectedItem;
            }

            Item newItem = new Item(NameTextBox.Text, DescriptionTextBox.Text, cost, cat);

            _items.Add(newItem);
            _currentItem = null;

            ApplyFilterAndSort();

            ClearItemInfo();
            ItemsListBox.SelectedIndex = -1;
        }

        /// <summary>
        /// Обрабатывает нажатие на кнопку удаления товара.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (_currentItem == null) return;

            _items.Remove(_currentItem);
            _currentItem = null;

            ApplyFilterAndSort();
        }

        /// <summary>
        /// Обрабатывает изменение стоимости товара.
        /// </summary>
        private void CostTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentItem == null) return;

            try
            {
                double cost = double.Parse(CostTextBox.Text);
                _currentItem.Cost = cost;
                CostTextBox.BackColor = Color.White;
            }
            catch
            {
                CostTextBox.BackColor = Color.LightCoral;
            }
        }

        /// <summary>
        /// Обрабатывает изменение названия товара.
        /// </summary>
        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentItem == null) return;

            try
            {
                _currentItem.Name = NameTextBox.Text;
                ApplyFilterAndSort();
                NameTextBox.BackColor = Color.White;
            }
            catch
            {
                NameTextBox.BackColor = Color.LightCoral;
            }
        }

        /// <summary>
        /// Обновляет название товара в списке после завершения редактирования.
        /// </summary>
        private void NameTextBox_Leave(object sender, EventArgs e)
        {
            UpdateItemInfo();
        }

        /// <summary>
        /// Обрабатывает изменение описания товара.
        /// </summary>
        private void DescriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentItem == null) return;

            try
            {
                _currentItem.Info = DescriptionTextBox.Text;
                DescriptionTextBox.BackColor = Color.White;
            }
            catch
            {
                DescriptionTextBox.BackColor = Color.LightCoral;
            }
        }

        /// <summary>
        /// Обрабатывает изменение выбранной категории в ComboBox.
        /// </summary>
        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating || _currentItem == null) return;
            _currentItem.Category = (Category)CategoryComboBox.SelectedItem;
        }

        /// <summary>
        /// Обрабатывает изменение текста в поле поиска, выполняя фильтрацию списка товаров.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void FindTextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSort();
        }

        /// <summary>
        /// Обрабатывает выбор способа сортировки в выпадающем списке, переупорядочивая список товаров.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrderByComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilterAndSort();
        }
    }
}