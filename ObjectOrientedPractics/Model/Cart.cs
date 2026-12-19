namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные о корзине товаров покупателя.
    /// </summary>
    public class Cart : ICloneable
    {
        /// <summary>
        /// Список товаров в корзине.
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Возвращает и задаёт список товаров в корзине.
        /// </summary>
        public List<Item> Items
        {
            get 
            { 
                return _items; 
            }
            set 
            { 
                _items = value; 
            }
        }

        /// <summary>
        /// Возвращает общую стоимость всех товаров в корзине.
        /// </summary>
        public double Amount
        {
            get
            {
                if (Items == null || Items.Count == 0)
                {
                    return 0.0;
                }
                return Items.Sum(item => item.Cost); 
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Cart"/>.
        /// </summary>
        public Cart()
        {
            _items = new List<Item>();
        }

        /// <summary>
        /// Создает глубокую копию текущей корзины вместе со всеми товарами.
        /// </summary>
        public object Clone()
        {
            var cartCopy = new Cart();
            if (Items != null)
            {
                cartCopy.Items = new System.Collections.Generic.List<Item>();
                foreach (var item in Items)
                {
                    cartCopy.Items.Add((Item)item.Clone());
                }
            }
            return cartCopy;
        }
    }
}
