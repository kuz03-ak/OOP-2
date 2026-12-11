namespace GameApp;

// Базовый абстрактный класс «Игра»
public abstract class Game
{
    // Защищенные поля (доступны классу и наследникам)
    protected long _id;
    protected string _title = "";
    protected string _developer = "";
    protected double _basePrice;

    // Идентификатор записи в базе данных
    public long Id
    {
        get { return _id; }
        set { _id = value; }
    }

    // Название игры с проверкой на пустую строку
    public string Title
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Название игры не должно быть пустым.");
            }
            _title = value.Trim();
        }
    }

    // Компания-разработчик с проверкой
    public string Developer
    {
        get { return _developer; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Имя разработчика не должно быть пустым.");
            }
            _developer = value.Trim();
        }
    }

    // Базовая стоимость игры (не может быть отрицательной)
    public double BasePrice
    {
        get { return _basePrice; }
        set
        {
            if (!double.IsFinite(value) || value < 0)
            {
                throw new ArgumentException("Цена не может быть отрицательной.");
            }
            _basePrice = value;
        }
    }

    // Конструктор по умолчанию (делегирует вызов полному конструктору)
    public Game() : this(0, "Без названия", "Неизвестен", 0.0)
    {
    }

    // Конструктор с частичной инициализацией
    public Game(string title, string developer) : this(0, title, developer, 0.0)
    {
    }

    // Конструктор копирования (создает дубликат переданного объекта)
    public Game(Game other) : this(other.Id, other.Title, other.Developer, other.BasePrice)
    {
    }

    // Основной параметризованный конструктор
    public Game(long id, string title, string developer, double basePrice)
    {
        Id = id;
        Title = title;
        Developer = developer;
        BasePrice = basePrice;
    }

    // --- Собственные методы базового класса ---

    // Смена названия игры
    public void Rename(string newTitle)
    {
        Title = newTitle;
    }

    // Смена разработчика
    public void ChangeDeveloper(string newDeveloper)
    {
        Developer = newDeveloper;
    }

    // Краткая строка для вывода информации
    public string ShortInfo()
    {
        return $"{Title} ({Developer}) — {BasePrice:F2} руб.";
    }

    // Проверка, один ли разработчик у двух игр
    public bool IsSameDeveloper(Game other)
    {
        return string.Equals(Developer, other.Developer, StringComparison.OrdinalIgnoreCase);
    }

    // Применение скидки в процентах (0..100)
    public void ApplyDiscount(double percent)
    {
        if (percent <= 0 || percent > 100)
        {
            throw new ArgumentException("Скидка должна быть в диапазоне от 1 до 100%.");
        }
        BasePrice = Math.Round(BasePrice * (1.0 - percent / 100.0), 2);
    }

    //Чисто виртуальные (абстрактные) методы для полиморфизма
    public abstract string Type();                  // Тип игры
    public abstract string Description();           // Полное текстовое описание
    public abstract void ChangeProperty();          // Изменение ключевого свойства
    public abstract string Feature();              // Особенность/классификация
    public abstract void Restore();                 // Восстановление базового состояния
    public abstract double CalculateTotalPrice();   // Расчет полной стоимости (с учетом DLC или Battle Pass)
}
