namespace GameApp;

// Класс-наследник «Одиночная сюжетная игра»
public class SinglePlayerGame : Game
{
    // Собственные поля одиночной игры
    protected int _storyHours;
    protected bool _hasDlc;
    protected double _dlcPrice;
    private double _originalPrice;

    // Время прохождения сюжета в часах
    public int StoryHours
    {
        get { return _storyHours; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Время сюжета должно быть положительным числом.");
            }
            _storyHours = value;
        }
    }

    // Признак наличия DLC к покупке
    public bool HasDlc
    {
        get { return _hasDlc; }
        set { _hasDlc = value; }
    }

    // Стоимость DLC
    public double DlcPrice
    {
        get { return _dlcPrice; }
        set
        {
            if (!double.IsFinite(value) || value < 0)
            {
                throw new ArgumentException("Цена DLC не может быть отрицательной.");
            }
            _dlcPrice = value;
        }
    }

    // 1. Конструктор по умолчанию
    public SinglePlayerGame()
        : this(0, "Без названия", "Неизвестен", 999.0, 15, false, 0.0)
    {
    }

    // 2. Конструктор с частичной инициализацией
    public SinglePlayerGame(string title, string developer)
        : this(0, title, developer, 1499.0, 20, false, 0.0)
    {
    }

    // 3. Полный конструктор для добавления новой игры (без ID)
    public SinglePlayerGame(string title, string developer, double basePrice, int storyHours, bool hasDlc, double dlcPrice)
        : this(0, title, developer, basePrice, storyHours, hasDlc, dlcPrice)
    {
    }

    // 4. Полный конструктор для загрузки из БД (с ID)
    public SinglePlayerGame(long id, string title, string developer, double basePrice, int storyHours, bool hasDlc, double dlcPrice)
        : base(id, title, developer, basePrice)
    {
        StoryHours = storyHours;
        HasDlc = hasDlc;
        DlcPrice = dlcPrice;
        _originalPrice = basePrice;
    }

    // 5. Конструктор копирования
    public SinglePlayerGame(SinglePlayerGame other)
        : base(other)
    {
        StoryHours = other.StoryHours;
        HasDlc = other.HasDlc;
        DlcPrice = other.DlcPrice;
        _originalPrice = other._originalPrice;
    }

    // --- Собственные методы класса ---

    // Добавление сюжетного дополнения (DLC)
    public void AddDlc(double price)
    {
        if (HasDlc)
        {
            throw new InvalidOperationException("DLC уже включено в эту игру.");
        }
        HasDlc = true;
        DlcPrice = price;
        StoryHours += 10; // DLC расширяет сюжет на 10 часов
    }

    // Снятие дополнения
    public void RemoveDlc()
    {
        if (!HasDlc)
        {
            throw new InvalidOperationException("У этой игры нет включенного DLC.");
        }
        HasDlc = false;
        DlcPrice = 0.0;
        if (StoryHours > 10)
        {
            StoryHours -= 10;
        }
    }

    // Расчет общей цены комплекта с DLC
    public override double CalculateTotalPrice()
    {
        return BasePrice + (HasDlc ? DlcPrice : 0.0);
    }

    // Расчет стоимости бандла со скидкой на DLC
    public double CalculateBundlePrice(double dlcDiscountPercent)
    {
        if (!HasDlc)
        {
            return BasePrice;
        }
        if (dlcDiscountPercent < 0 || dlcDiscountPercent > 100)
        {
            throw new ArgumentException("Скидка должна быть от 0 до 100%.");
        }
        double discountedDlc = DlcPrice * (1.0 - dlcDiscountPercent / 100.0);
        return Math.Round(BasePrice + discountedDlc, 2);
    }

    // Расчет дней, необходимых для прохождения при заданной интенсивности
    public int CalculateCompletionDays(double hoursPerDay)
    {
        if (hoursPerDay <= 0)
        {
            throw new ArgumentException("Количество часов в день должно быть больше нуля.");
        }
        return (int)Math.Ceiling(StoryHours / hoursPerDay);
    }

    // Проверка, является ли сюжет длинным (> 30 часов)
    public bool IsLongStory()
    {
        return StoryHours > 30;
    }

    // --- Перекрытые методы базового класса ---

    // Перекрытый метод: тип игры
    public override string Type()
    {
        return "Одиночная игра";
    }

    // Перекрытый метод: подробное текстовое описание
    public override string Description()
    {
        string dlcInfo = HasDlc ? $"да (+{DlcPrice:F2} руб.)" : "нет";
        return $"{ShortInfo()}, сюжет: {StoryHours} ч., DLC: {dlcInfo}, Итого: {CalculateTotalPrice():F2} руб.";
    }

    // Перекрытый метод: изменение ключевого свойства (включение/отключение DLC)
    public override void ChangeProperty()
    {
        if (HasDlc)
        {
            RemoveDlc();
        }
        else
        {
            AddDlc(499.0); // стандартная цена дополнения по умолчанию
        }
    }

    // Перекрытый метод: классификационная особенность
    public override string Feature()
    {
        if (IsLongStory())
        {
            return "Эпическая сюжетная сага (>30 ч)";
        }
        return "Компактная сюжетная игра";
    }

    // Перекрытый метод: сброс измененной цены к начальной
    public override void Restore()
    {
        BasePrice = _originalPrice;
    }
}
