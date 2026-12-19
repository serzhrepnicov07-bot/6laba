using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Процентная скидка на определенную категорию товаров.
    /// </summary>
    public class PercentDiscount : IDiscount, IComparable<PercentDiscount>
    {
        /// <summary>
        /// Категория товаров, на которую действует скидка.
        /// </summary>
        private Category _category;

        /// <summary>
        /// Текущий размер скидки в процентах.
        /// </summary>
        private double _currentPercent;

        /// <summary>
        /// Общая сумма, на которую покупатель уже совершил покупки данной категории.
        /// </summary>
        private double _totalSpent;

        /// <summary>
        /// Возвращает описание скидки.
        /// </summary>
        public string Info => $"Процентная «{_category}» – {_currentPercent}%";

        /// <summary>
        /// Создаёт экземпляр класса <see cref="PercentDiscount"/>.
        /// </summary>
        /// <param name="category">Категория товаров, на которую действует скидка.</param>
        public PercentDiscount(Category category)
        {
            _category = category;
            _currentPercent = 1;
            _totalSpent = 0;
        }

        /// <summary>
        /// Рассчитывает возможный размер скидки для списка товаров.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки.</returns>
        public double Calculate(List<Item> items)
        {
            if (items == null) return 0;

            double categorySum = items.Where(i => i.Category == _category).Sum(i => i.Cost);
            return categorySum * (_currentPercent / 100);
        }

        /// <summary>
        /// Применяет скидку. Возвращает размер скидки.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки.</returns>
        public double Apply(List<Item> items)
        {
            return Calculate(items);
        }

        /// <summary>
        /// Обновляет размер скидки на основе новой покупки.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        public void Update(List<Item> items)
        {
            if (items == null) return;

            double categorySum = 0;
            foreach (var item in items)
            {
                if (item.Category == _category)
                {
                    categorySum += item.Cost;
                }
            }

            _totalSpent += categorySum;

            int newPercent = 1 + (int)(_totalSpent / 1000);

            if (newPercent > 10)
            {
                _currentPercent = 10;
            }
            else
            {
                _currentPercent = newPercent;
            }
        }

        /// <summary>
        /// Сравнивает текущую скидку с другой по проценту скидки.
        /// </summary>
        public int CompareTo(PercentDiscount other)
        {
            if (other is null) return 1;
            return _currentPercent.CompareTo(other._currentPercent);
        }
    }
}