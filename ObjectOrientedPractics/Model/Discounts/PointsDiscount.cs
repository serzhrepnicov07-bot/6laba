namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Скидка накопительных баллов.
    /// </summary>
    public class PointsDiscount : IDiscount, IComparable<PointsDiscount>
    {
        /// <summary>
        /// Количество накопленных баллов.
        /// </summary>
        private int _points;

        /// <summary>
        /// Возвращает описание скидки.
        /// </summary>
        public string Info => $"Накопительная – {_points} баллов";

        /// <summary>
        /// Создаёт экземпляр класса <see cref="PointsDiscount"/>.
        /// </summary>
        public PointsDiscount()
        {
            _points = 0;
        }

        /// <summary>
        /// Рассчитывает возможный размер скидки для списка товаров.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки.</returns>
        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0) return 0;

            double totalCost = items.Sum(i => i.Cost);
            double maxDiscount = totalCost * 0.3; // Скидка не более 30%

            if (_points > maxDiscount) return Math.Round(maxDiscount, 2);
            return _points;
        }

        /// <summary>
        /// Применяет скидку и списывает баллы.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки.</returns>
        public double Apply(List<Item> items)
        {
            double discount = Calculate(items);
            _points -= (int)discount;
            return discount;
        }

        /// <summary>
        /// Начисляет баллы после покупки (10% от суммы).
        /// </summary>
        /// <param name="items">Список товаров.</param>
        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0) return;

            double totalCost = items.Sum(i => i.Cost);
            _points += (int)Math.Ceiling(totalCost * 0.1); // Округление в большую сторону
        }

        /// <summary>
        /// Сравнивает текущую скидку с другой по количеству баллов.
        /// </summary>
        public int CompareTo(PointsDiscount other)
        {
            if (other is null) return 1;
            return _points.CompareTo(other._points);
        }
    }
}