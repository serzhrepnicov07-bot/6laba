using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Предоставляет методы для фильтрации и сортировки данных с использованием делегатов.
    /// </summary>
    public static class DataTools
    {
        /// <summary>
        /// Фильтрует список элементов по заданному критерию.
        /// </summary>
        /// <typeparam name="T">Тип элементов списка.</typeparam>
        /// <param name="items">Исходный список элементов.</param>
        /// <param name="predicate">Делегат-предикат, определяющий условие отбора.</param>
        /// <returns>Новый список отфильтрованных элементов.</returns>
        public static List<T> Filter<T>(List<T> items, Func<T, bool> predicate)
        {
            List<T> result = new List<T>();

            if (items == null || predicate == null)
            {
                return result;
            }

            for (int i = 0; i < items.Count; i++)
            {
                if (predicate(items[i]))
                {
                    result.Add(items[i]);
                }
            }

            return result;
        }

        /// <summary>
        /// Сортирует список элементов пузырьковым методом на основе переданного делегата сравнения.
        /// </summary>
        /// <typeparam name="T">Тип элементов списка.</typeparam>
        /// <param name="items">Исходный список элементов.</param>
        /// <param name="compare">Делегат сравнения двух элементов. Возвращает true, если требуется перестановка.</param>
        /// <returns>Новый отсортированный список элементов.</returns>
        public static List<T> Sort<T>(List<T> items, Func<T, T, bool> compare)
        {
            if (items == null)
            {
                return new List<T>();
            }

            List<T> result = new List<T>(items);

            if (compare == null)
            {
                return result;
            }

            for (int i = 0; i < result.Count; i++)
            {
                for (int j = 1; j < result.Count; j++)
                {
                    if (compare(result[j], result[j - 1]))
                    {
                        T temp = result[j];
                        result[j] = result[j - 1];
                        result[j - 1] = temp;
                    }
                }
            }

            return result;
        }

        #region Критерии фильтрации и сортировки для Item

        /// <summary>
        /// Фильтрация товаров со стоимостью выше 5000.
        /// </summary>
        public static bool IsCostGreaterThan5000(Item item)
        {
            return item.Cost > 5000;
        }

        /// <summary>
        /// Сравнение двух товаров по имени по возрастанию алфавитный порядок
        /// </summary>
        public static bool CompareByName(Item x1, Item x2)
        {
            return string.Compare(x1.Name, x2.Name, StringComparison.OrdinalIgnoreCase) < 0;
        }

        /// <summary>
        /// Сравнение двух товаров по возрастанию стоимости.
        /// </summary>
        public static bool CompareByCostAscending(Item x1, Item x2)
        {
            return x1.Cost < x2.Cost;
        }

        /// <summary>
        /// Сравнение двух товаров по убыванию стоимости.
        /// </summary>
        public static bool CompareByCostDescending(Item x1, Item x2)
        {
            return x1.Cost > x2.Cost;
        }

        #endregion
    }
}