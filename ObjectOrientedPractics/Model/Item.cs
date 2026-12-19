using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
namespace ObjectOrientedPractics.Model;

/// <summary>
/// Хранит данные о товаре.
/// </summary>
public class Item : ICloneable, IEquatable<Item>, IComparable<Item>, IComparable
{
    /// <summary>
    /// Id товара.
    /// </summary>
    private readonly int _id;

    /// <summary>
    /// Название товара.
    /// </summary>
    private string _name;

    /// <summary>
    /// Описание товара.
    /// </summary>
    private string _info;

    /// <summary>
    /// Стоимость товара. 
    /// </summary>
    private double _cost;

    /// <summary>
    /// Возвращает Id товара.
    /// </summary>
    public int Id 
    {
        get
        { 
            return _id; 
        }
    }

    /// <summary>
    /// Возвращает и задаёт имя товара.
    /// </summary>
    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 200, "Name");

            _name = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт описание товара. Не более 1000 символов.
    /// </summary>
    public string Info
    {
        get 
        { 
            return _info; 
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 1000, "Info");

            _info = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт стоимость товара. От 0 до 100000.
    /// </summary>
    public double Cost
    {
        get
        { 
            return _cost; 
        }
        set 
        {
            ValueValidator.AssertOnRange(value, 0, 100000, "Cost");

            _cost = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт категорию товара.
    /// </summary>
    public Category Category { get; set; }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Item"/>.
    /// </summary>
    /// <param name="name">Название товара.</param>
    /// <param name="info">Описание товара.</param>
    /// <param name="cost">Стоимость товара.</param>
    /// <param name="categoty">Категория товара.</param>
    public Item(string name, string info, double cost, Category category)
    {
        Name = name;
        Info = info;
        Cost = cost;
        Category = category;
        _id = IdGenerator.GetNextId();
    }

    /// <summary>
    /// Создает полную копию текущего товара.
    /// </summary>
    public object Clone()
    {
        return new Item(Name, Info, Cost, Category);
    }

    /// <summary>
    /// Определяет, равен ли заданный товар текущему.
    /// </summary>
    public bool Equals(Item other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Name == other.Name &&
               Info == other.Info &&
               Cost.Equals(other.Cost) &&
               Category == other.Category;
    }

    /// <summary>
    /// Определяет, равен ли заданный объект текущему товару.
    /// </summary>
    public override bool Equals(object obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj is Item other && Equals(other);
    }

    /// <summary>
    /// Возвращает хэш-код для текущего товара.
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Info, Cost, (int)Category);
    }

    /// <summary>
    /// Сравнивает текущий товар с другим по стоимости.
    /// </summary>
    public int CompareTo(Item other)
    {
        if (other is null) return 1;
        return Cost.CompareTo(other.Cost);
    }

    /// <summary>
    /// Сравнивает текущий товар с объектом.
    /// </summary>
    public int CompareTo(object obj)
    {
        if (obj is null) return 1;
        if (obj is Item other) return CompareTo(other);
        throw new ArgumentException("Объект не является Item");
    }

}
