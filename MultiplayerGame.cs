namespace GameApp;

// Класс-наследник «Сетевая онлайн-игра»
public class MultiplayerGame : Game
{
    // Собственные поля сетевой игры
    protected int _maxPlayers;
    protected string _serverRegion = "Европа";
    protected bool _hasBattlePass;
    protected double _battlePassPrice;
    private double _originalPrice;

    // Максимальное количество игроков на сервере
    public int MaxPlayers
    {
        get { return _maxPlayers; }
        set
        {
            if (value < 2)
            {
                throw new ArgumentException("В сетевой игре должно быть не менее 2 игроков.");
            }
            _maxPlayers = value;
        }
    }

    // Регион размещения игровых серверов
    public string ServerRegion
    {
        get { return _serverRegion; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Регион сервера не должен быть пустым.");
            }
            _serverRegion = value.Trim();
        }
    }

    // Включен ли сезонный боевой пропуск (Battle Pass)
    public bool HasBattlePass
    {
        get { return _hasBattlePass; }
        set { _hasBattlePass = value; }
    }

    // Стоимость сезонного боевого пропуска
    public double BattlePassPrice
    {
        get { return _battlePassPrice; }
        set
        {
            if (!double.IsFinite(value) || value < 0)
            {
                throw new ArgumentException("Цена Battle Pass не может быть отрицательной.");
            }
            _battlePassPrice = value;
        }
    }

    // 1. Конструктор по умолчанию
    public MultiplayerGame()
        : this(0, "Без названия", "Неизвестен", 1499.0, 32, "Европа", false, 0.0)
    {
    }

    // 2. Конструктор с частичной инициализацией
    public MultiplayerGame(string title, string developer)
        : this(0, title, developer, 0.0, 16, "Европа", false, 0.0)
    {
    }

    // 3. Полный конструктор для добавления новой игры (без ID)
    public MultiplayerGame(string title, string developer, double basePrice, int maxPlayers, string serverRegion, bool hasBattlePass, double battlePassPrice = 0.0)
        : this(0, title, developer, basePrice, maxPlayers, serverRegion, hasBattlePass, battlePassPrice)
    {
    }

    // 4. Полный конструктор для загрузки из БД (с ID)
    public MultiplayerGame(long id, string title, string developer, double basePrice, int maxPlayers, string serverRegion, bool hasBattlePass, double battlePassPrice = 0.0)
        : base(id, title, developer, basePrice)
    {
        MaxPlayers = maxPlayers;
        ServerRegion = serverRegion;
        HasBattlePass = hasBattlePass;
        BattlePassPrice = battlePassPrice;
        _originalPrice = basePrice;
    }

    // 5. Конструктор копирования
    public MultiplayerGame(MultiplayerGame other)
        : base(other)
    {
        MaxPlayers = other.MaxPlayers;
        ServerRegion = other.ServerRegion;
        HasBattlePass = other.HasBattlePass;
        BattlePassPrice = other.BattlePassPrice;
        _originalPrice = other._originalPrice;
    }

    // --- Собственные методы класса ---

    // Смена региона сервера ("Европа" <-> "Сев. Америка" <-> "Азия")
    public void SwitchRegion()
    {
        if (ServerRegion == "Европа")
        {
            ServerRegion = "Сев. Америка";
        }
        else if (ServerRegion == "Сев. Америка")
        {
            ServerRegion = "Азия";
        }
        else
        {
            ServerRegion = "Европа";
        }
    }

    // Переключение статуса боевого пропуска с установкой цены
    public void ToggleBattlePass(double price = 699.0)
    {
        if (HasBattlePass)
        {
            HasBattlePass = false;
            BattlePassPrice = 0.0;
        }
        else
        {
            HasBattlePass = true;
            BattlePassPrice = price;
        }
    }

    // Расчет полной стоимости комплекта (базовая цена + Battle Pass, если включен)
    public override double CalculateTotalPrice()
    {
        return BasePrice + (HasBattlePass ? BattlePassPrice : 0.0);
    }

    // Расчет стоимости оптовой покупки N копий с групповой скидкой
    public double CalculateBulkPrice(int copiesCount, double discountPercent = 15.0)
    {
        if (copiesCount <= 0)
        {
            throw new ArgumentException("Количество копий должно быть больше нуля.");
        }
        if (discountPercent < 0 || discountPercent > 100)
        {
            throw new ArgumentException("Скидка должна быть в диапазоне от 0 до 100%.");
        }
        double total = copiesCount * BasePrice * (1.0 - discountPercent / 100.0);
        return Math.Round(total, 2);
    }

    // Расчет количества полных команд при заданном размере сквада
    public int CalculateTeamsCount(int teamSize)
    {
        if (teamSize <= 0)
        {
            throw new ArgumentException("Размер команды должен быть больше нуля.");
        }
        return MaxPlayers / teamSize;
    }

    // Проверка на масштабный онлайн (32+ игроков)
    public bool IsMassiveOnline()
    {
        return MaxPlayers >= 32;
    }

    // --- Перекрытые методы базового класса ---

    // Перекрытый метод: тип игры
    public override string Type()
    {
        return "Сетевая игра";
    }

    // Перекрытый метод: подробное текстовое описание
    public override string Description()
    {
        string bpInfo = HasBattlePass ? $"активен (+{BattlePassPrice:F2} руб.)" : "нет";
        return $"{ShortInfo()}, серверов: {MaxPlayers} игр., регион: {ServerRegion}, Battle Pass: {bpInfo}, Итого: {CalculateTotalPrice():F2} руб.";
    }

    // Перекрытый метод: изменение свойства (смена региона сервера)
    public override void ChangeProperty()
    {
        SwitchRegion();
    }

    // Перекрытый метод: классификационная особенность
    public override string Feature()
    {
        if (IsMassiveOnline())
        {
            return "Масштабные онлайн-баталии (32+ чел.)";
        }
        return "Сессионный кооператив";
    }

    // Перекрытый метод: сброс измененной цены к начальной
    public override void Restore()
    {
        BasePrice = _originalPrice;
    }
}
