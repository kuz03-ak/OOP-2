    using System.Data;

namespace GameApp;

public partial class Form1 : Form
{
    // Поле доступа к базе данных и полиморфный список объектов (работа через базовый тип Game)
    private GameDatabase? database;
    private List<Game> games = new List<Game>();

    // Выбранная игра для операции сравнения разработчиков
    private Game? firstGameForComparison;

    // Основная таблица отображения игр
    private DataGridView gameList = new DataGridView();

    // Кнопки основных операций над списком
    private Button infoButton = new Button();
    private Button changePropButton = new Button();
    private Button deleteButton = new Button();
    private Button cloneButton = new Button();
    private Button reloadButton = new Button();
    private Button selectFirstButton = new Button();
    private Button compareButton = new Button();
    private Button restoreButton = new Button();

    // Элементы ввода для базовых полей
    private GroupBox editGroupBox = new GroupBox();
    private Label titleLabel = new Label();
    private TextBox titleTextBox = new TextBox();
    private Label devLabel = new Label();
    private TextBox devTextBox = new TextBox();
    private Label priceLabel = new Label();
    private TextBox priceTextBox = new TextBox();
    private Label gameTypeLabel = new Label();
    private ComboBox gameTypeComboBox = new ComboBox();

    // Элементы ввода для одиночной игры
    private Label storyHoursLabel = new Label();
    private TextBox storyHoursTextBox = new TextBox();
    private CheckBox hasDlcCheckBox = new CheckBox();
    private Label dlcPriceLabel = new Label();
    private TextBox dlcPriceTextBox = new TextBox();

    // Элементы ввода для сетевой игры
    private Label maxPlayersLabel = new Label();
    private TextBox maxPlayersTextBox = new TextBox();
    private Label serverRegionLabel = new Label();
    private ComboBox serverRegionComboBox = new ComboBox();
    private CheckBox battlePassCheckBox = new CheckBox();
    private Label battlePassPriceLabel = new Label();
    private TextBox battlePassPriceTextBox = new TextBox();

    // Кнопки добавления и сохранения
    private Button addButton = new Button();
    private Button editButton = new Button();

    // Панель специфичных методов из ЛР1
    private GroupBox specialOpsGroupBox = new GroupBox();

    // Одиночные операции
    private GroupBox singleOpsBox = new GroupBox();
    private Button toggleDlcButton = new Button();
    private Label hoursPerDayLabel = new Label();
    private TextBox hoursPerDayTextBox = new TextBox();
    private Button calcDaysButton = new Button();
    private Label dlcDiscountLabel = new Label();
    private TextBox dlcDiscountTextBox = new TextBox();
    private Button calcBundleButton = new Button();

    // Сетевые операции
    private GroupBox multiOpsBox = new GroupBox();
    private Button switchRegionButton = new Button();
    private Button toggleBpButton = new Button();
    private Label bulkCopiesLabel = new Label();
    private TextBox bulkCopiesTextBox = new TextBox();
    private Label bulkDiscountLabel = new Label();
    private TextBox bulkDiscountTextBox = new TextBox();
    private Button calcBulkButton = new Button();
    private Label teamSizeLabel = new Label();
    private TextBox teamSizeTextBox = new TextBox();
    private Button calcTeamsButton = new Button();

    // Общая скидка (базовый метод Game.ApplyDiscount)
    private Label discountPercentLabel = new Label();
    private TextBox discountPercentTextBox = new TextBox();
    private Button applyDiscountButton = new Button();

    // Свойство для получения и установки индекса текущей выбранной строки
    private int SelectedGameIndex
    {
        get
        {
            if (gameList.SelectedRows.Count == 0)
            {
                return -1;
            }
            return gameList.SelectedRows[0].Index;
        }
        set
        {
            if (value < 0 || value >= gameList.Rows.Count)
            {
                gameList.CurrentCell = null;
                gameList.ClearSelection();
                return;
            }
            gameList.CurrentCell = gameList.Rows[value].Cells[0];
            gameList.Rows[value].Selected = true;
        }
    }

    public Form1()
    {
        InitializeComponent();
        InitializeDatabaseConnection();
        BuildUserInterface();

        RefreshGameList();
        UpdateCategoryFieldsVisibility();
    }

    // Инициализация подключения к базе данных PostgreSQL (game_store_lab2)
    private void InitializeDatabaseConnection()
    {
        try
        {
            database = new GameDatabase();
            database.EnsureTablesExist();
            games = database.GetGames();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось подключиться к базе данных PostgreSQL:\n{ex.Message}",
                "Ошибка подключения к БД",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // Построение графического интерфейса
    private void BuildUserInterface()
    {
        Text = database != null
            ? $"Каталог компьютерных игр (ЛР 2 — PostgreSQL: {database.DatabaseName})"
            : "Каталог компьютерных игр (ЛР 2)";
        ClientSize = new Size(1280, 700);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // 1. Таблица DataGridView (8 колонок на всю ширину окна)
        gameList.SetBounds(20, 20, 1240, 240);
        gameList.ReadOnly = true;
        gameList.AllowUserToAddRows = false;
        gameList.AllowUserToDeleteRows = false;
        gameList.MultiSelect = false;
        gameList.RowHeadersVisible = false;
        gameList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gameList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        gameList.Columns.Add("Id", "ID");
        gameList.Columns.Add("Title", "Название");
        gameList.Columns.Add("Developer", "Разработчик");
        gameList.Columns.Add("GameType", "Вид игры");
        gameList.Columns.Add("Details", "Параметры (сюжет / сервер)");
        gameList.Columns.Add("BasePrice", "Базовая цена");
        gameList.Columns.Add("ExtraPrice", "Доп. контент (DLC/Pass)");
        gameList.Columns.Add("TotalPrice", "Итоговая цена");

        gameList.Columns["Id"].FillWeight = 5;
        gameList.Columns["Title"].FillWeight = 19;
        gameList.Columns["Developer"].FillWeight = 14;
        gameList.Columns["GameType"].FillWeight = 11;
        gameList.Columns["Details"].FillWeight = 16;
        gameList.Columns["BasePrice"].FillWeight = 11;
        gameList.Columns["ExtraPrice"].FillWeight = 13;
        gameList.Columns["TotalPrice"].FillWeight = 11;

        foreach (DataGridViewColumn col in gameList.Columns)
        {
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        gameList.SelectionChanged += GameList_SelectedIndexChanged;
        Controls.Add(gameList);

        // 2. Кнопки основных операций над таблицей (ряд 1)
        infoButton.Text = "Инфо об игре";
        infoButton.SetBounds(20, 270, 140, 32);
        infoButton.Click += InfoButton_Click;
        Controls.Add(infoButton);

        changePropButton.Text = "Сменить свойство";
        changePropButton.SetBounds(170, 270, 150, 32);
        changePropButton.Click += ChangePropButton_Click;
        Controls.Add(changePropButton);

        deleteButton.Text = "Удалить игру";
        deleteButton.SetBounds(330, 270, 140, 32);
        deleteButton.Click += DeleteButton_Click;
        Controls.Add(deleteButton);

        cloneButton.Text = "Клонировать";
        cloneButton.SetBounds(480, 270, 140, 32);
        cloneButton.Click += CloneButton_Click;
        Controls.Add(cloneButton);

        reloadButton.Text = "Обновить из БД";
        reloadButton.SetBounds(630, 270, 160, 32);
        reloadButton.Click += ReloadButton_Click;
        Controls.Add(reloadButton);

        // Ряд 2
        selectFirstButton.Text = "Выбрать для сравнения";
        selectFirstButton.SetBounds(20, 310, 180, 30);
        selectFirstButton.Click += SelectFirstButton_Click;
        Controls.Add(selectFirstButton);

        compareButton.Text = "Сравнить разработчиков";
        compareButton.SetBounds(210, 310, 180, 30);
        compareButton.Click += CompareButton_Click;
        Controls.Add(compareButton);

        restoreButton.Text = "Сбросить цену (Restore)";
        restoreButton.SetBounds(400, 310, 180, 30);
        restoreButton.Click += RestoreButton_Click;
        Controls.Add(restoreButton);

        // 3. Панель добавления / редактирования (слева внизу)
        editGroupBox.Text = "Параметры игры (Добавление / Редактирование)";
        editGroupBox.SetBounds(20, 350, 440, 330);

        titleLabel.Text = "Название:";
        titleLabel.SetBounds(15, 25, 120, 20);
        editGroupBox.Controls.Add(titleLabel);
        titleTextBox.SetBounds(140, 22, 280, 23);
        editGroupBox.Controls.Add(titleTextBox);

        devLabel.Text = "Разработчик:";
        devLabel.SetBounds(15, 55, 120, 20);
        editGroupBox.Controls.Add(devLabel);
        devTextBox.SetBounds(140, 52, 280, 23);
        editGroupBox.Controls.Add(devTextBox);

        priceLabel.Text = "Цена (руб):";
        priceLabel.SetBounds(15, 85, 120, 20);
        editGroupBox.Controls.Add(priceLabel);
        priceTextBox.SetBounds(140, 82, 130, 23);
        editGroupBox.Controls.Add(priceTextBox);

        gameTypeLabel.Text = "Вид игры:";
        gameTypeLabel.SetBounds(15, 115, 120, 20);
        editGroupBox.Controls.Add(gameTypeLabel);
        gameTypeComboBox.SetBounds(140, 112, 180, 23);
        gameTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        gameTypeComboBox.Items.AddRange(new object[] { "Одиночная игра", "Сетевая игра" });
        gameTypeComboBox.SelectedIndex = 0;
        gameTypeComboBox.SelectedIndexChanged += (s, e) => UpdateCategoryFieldsVisibility();
        editGroupBox.Controls.Add(gameTypeComboBox);

        // Поля одиночной игры
        storyHoursLabel.Text = "Сюжет (ч):";
        storyHoursLabel.SetBounds(15, 150, 120, 20);
        editGroupBox.Controls.Add(storyHoursLabel);
        storyHoursTextBox.SetBounds(140, 147, 80, 23);
        editGroupBox.Controls.Add(storyHoursTextBox);

        hasDlcCheckBox.Text = "Включить DLC";
        hasDlcCheckBox.SetBounds(140, 175, 120, 22);
        hasDlcCheckBox.CheckedChanged += (s, e) => dlcPriceTextBox.Enabled = hasDlcCheckBox.Checked;
        editGroupBox.Controls.Add(hasDlcCheckBox);

        dlcPriceLabel.Text = "Цена DLC (руб):";
        dlcPriceLabel.SetBounds(15, 205, 120, 20);
        editGroupBox.Controls.Add(dlcPriceLabel);
        dlcPriceTextBox.SetBounds(140, 202, 100, 23);
        dlcPriceTextBox.Text = "0";
        dlcPriceTextBox.Enabled = false;
        editGroupBox.Controls.Add(dlcPriceTextBox);

        // Поля сетевой игры
        maxPlayersLabel.Text = "Игроков (макс):";
        maxPlayersLabel.SetBounds(15, 150, 120, 20);
        editGroupBox.Controls.Add(maxPlayersLabel);
        maxPlayersTextBox.SetBounds(140, 147, 80, 23);
        editGroupBox.Controls.Add(maxPlayersTextBox);

        serverRegionLabel.Text = "Регион сервера:";
        serverRegionLabel.SetBounds(15, 180, 120, 20);
        editGroupBox.Controls.Add(serverRegionLabel);
        serverRegionComboBox.SetBounds(140, 177, 160, 23);
        // DropDown позволяет отображать и вводить любой регион (в т.ч. изменённый вручную в pgAdmin)
        serverRegionComboBox.DropDownStyle = ComboBoxStyle.DropDown;
        serverRegionComboBox.Items.AddRange(new object[] { "Европа", "Сев. Америка", "Азия" });
        serverRegionComboBox.SelectedIndex = 0;
        editGroupBox.Controls.Add(serverRegionComboBox);

        battlePassCheckBox.Text = "Сезонный Battle Pass";
        battlePassCheckBox.SetBounds(140, 208, 160, 22);
        battlePassCheckBox.CheckedChanged += (s, e) => battlePassPriceTextBox.Enabled = battlePassCheckBox.Checked;
        editGroupBox.Controls.Add(battlePassCheckBox);

        battlePassPriceLabel.Text = "Цена Pass (руб):";
        battlePassPriceLabel.SetBounds(15, 235, 120, 20);
        editGroupBox.Controls.Add(battlePassPriceLabel);
        battlePassPriceTextBox.SetBounds(140, 232, 100, 23);
        battlePassPriceTextBox.Text = "0";
        battlePassPriceTextBox.Enabled = false;
        editGroupBox.Controls.Add(battlePassPriceTextBox);

        // Кнопки добавления и сохранения
        addButton.Text = "Добавить игру в БД";
        addButton.SetBounds(15, 275, 190, 38);
        addButton.Click += AddButton_Click;
        editGroupBox.Controls.Add(addButton);

        editButton.Text = "Сохранить изменения";
        editButton.SetBounds(220, 275, 200, 38);
        editButton.Click += EditButton_Click;
        editGroupBox.Controls.Add(editButton);

        Controls.Add(editGroupBox);

        // 4. Панель специфичных методов из ЛР1 (справа)
        specialOpsGroupBox.Text = "Специфические методы классов (ЛР 1)";
        specialOpsGroupBox.SetBounds(480, 350, 780, 330);

        // Блок одиночных игр
        singleOpsBox.Text = "Одиночная игра (SinglePlayerGame)";
        singleOpsBox.SetBounds(15, 25, 360, 210);

        toggleDlcButton.Text = "Добавить / Убрать DLC (в БД)";
        toggleDlcButton.SetBounds(15, 25, 330, 30);
        toggleDlcButton.Click += ToggleDlcButton_Click;
        singleOpsBox.Controls.Add(toggleDlcButton);

        hoursPerDayLabel.Text = "Часов игры в день:";
        hoursPerDayLabel.SetBounds(15, 70, 140, 20);
        singleOpsBox.Controls.Add(hoursPerDayLabel);
        hoursPerDayTextBox.SetBounds(160, 67, 50, 23);
        hoursPerDayTextBox.Text = "2";
        singleOpsBox.Controls.Add(hoursPerDayTextBox);

        calcDaysButton.Text = "Рассчитать дни прохождения";
        calcDaysButton.SetBounds(15, 102, 330, 30);
        calcDaysButton.Click += CalcDaysButton_Click;
        singleOpsBox.Controls.Add(calcDaysButton);

        dlcDiscountLabel.Text = "Скидка на DLC (%):";
        dlcDiscountLabel.SetBounds(15, 142, 140, 20);
        singleOpsBox.Controls.Add(dlcDiscountLabel);
        dlcDiscountTextBox.SetBounds(160, 139, 50, 23);
        dlcDiscountTextBox.Text = "15";
        singleOpsBox.Controls.Add(dlcDiscountTextBox);

        calcBundleButton.Text = "Рассчитать цену бандла";
        calcBundleButton.SetBounds(15, 170, 330, 30);
        calcBundleButton.Click += CalcBundleButton_Click;
        singleOpsBox.Controls.Add(calcBundleButton);

        specialOpsGroupBox.Controls.Add(singleOpsBox);

        // Блок сетевых игр
        multiOpsBox.Text = "Сетевая игра (MultiplayerGame)";
        multiOpsBox.SetBounds(390, 25, 375, 210);

        switchRegionButton.Text = "Сменить регион сервера (в БД)";
        switchRegionButton.SetBounds(15, 25, 345, 30);
        switchRegionButton.Click += SwitchRegionButton_Click;
        multiOpsBox.Controls.Add(switchRegionButton);

        toggleBpButton.Text = "Вкл/Выкл Battle Pass (в БД)";
        toggleBpButton.SetBounds(15, 62, 345, 30);
        toggleBpButton.Click += ToggleBpButton_Click;
        multiOpsBox.Controls.Add(toggleBpButton);

        bulkCopiesLabel.Text = "Копий:";
        bulkCopiesLabel.SetBounds(15, 105, 50, 20);
        multiOpsBox.Controls.Add(bulkCopiesLabel);
        bulkCopiesTextBox.SetBounds(70, 102, 40, 23);
        bulkCopiesTextBox.Text = "4";
        multiOpsBox.Controls.Add(bulkCopiesTextBox);

        bulkDiscountLabel.Text = "Скидка %:";
        bulkDiscountLabel.SetBounds(125, 105, 60, 20);
        multiOpsBox.Controls.Add(bulkDiscountLabel);
        bulkDiscountTextBox.SetBounds(190, 102, 40, 23);
        bulkDiscountTextBox.Text = "20";
        multiOpsBox.Controls.Add(bulkDiscountTextBox);

        calcBulkButton.Text = "Рассчитать опт на N копий";
        calcBulkButton.SetBounds(15, 134, 345, 30);
        calcBulkButton.Click += CalcBulkButton_Click;
        multiOpsBox.Controls.Add(calcBulkButton);

        teamSizeLabel.Text = "Размер сквада/команды:";
        teamSizeLabel.SetBounds(15, 175, 160, 20);
        multiOpsBox.Controls.Add(teamSizeLabel);
        teamSizeTextBox.SetBounds(180, 172, 45, 23);
        teamSizeTextBox.Text = "5";
        multiOpsBox.Controls.Add(teamSizeTextBox);

        calcTeamsButton.Text = "Сквады";
        calcTeamsButton.SetBounds(235, 171, 100, 26);
        calcTeamsButton.Click += CalcTeamsButton_Click;
        multiOpsBox.Controls.Add(calcTeamsButton);

        specialOpsGroupBox.Controls.Add(multiOpsBox);

        // Общая скидка (базовый класс Game)
        discountPercentLabel.Text = "Скидка на базовую цену игры (%):";
        discountPercentLabel.SetBounds(30, 260, 210, 20);
        specialOpsGroupBox.Controls.Add(discountPercentLabel);

        discountPercentTextBox.SetBounds(245, 257, 60, 23);
        discountPercentTextBox.Text = "10";
        specialOpsGroupBox.Controls.Add(discountPercentTextBox);

        applyDiscountButton.Text = "Применить скидку (сохранить в БД)";
        applyDiscountButton.SetBounds(320, 253, 270, 32);
        applyDiscountButton.Click += ApplyDiscountButton_Click;
        specialOpsGroupBox.Controls.Add(applyDiscountButton);

        Controls.Add(specialOpsGroupBox);
    }

    // Переключение видимости полей в зависимости от ComboBox («Одиночная» / «Сетевая»)
    private void UpdateCategoryFieldsVisibility()
    {
        bool isSingle = gameTypeComboBox.SelectedIndex == 0;

        // Поля одиночной игры
        storyHoursLabel.Visible = isSingle;
        storyHoursTextBox.Visible = isSingle;
        hasDlcCheckBox.Visible = isSingle;
        dlcPriceLabel.Visible = isSingle;
        dlcPriceTextBox.Visible = isSingle;

        // Поля сетевой игры
        maxPlayersLabel.Visible = !isSingle;
        maxPlayersTextBox.Visible = !isSingle;
        serverRegionLabel.Visible = !isSingle;
        serverRegionComboBox.Visible = !isSingle;
        battlePassCheckBox.Visible = !isSingle;
        battlePassPriceLabel.Visible = !isSingle;
        battlePassPriceTextBox.Visible = !isSingle;
    }

    // Очистка полей ввода (вызывается, если выбранная игра была удалена)
    private void ClearInputFields()
    {
        titleTextBox.Clear();
        devTextBox.Clear();
        priceTextBox.Clear();
        storyHoursTextBox.Clear();
        hasDlcCheckBox.Checked = false;
        dlcPriceTextBox.Text = "0";
        maxPlayersTextBox.Clear();
        serverRegionComboBox.Text = "Европа";
        battlePassCheckBox.Checked = false;
        battlePassPriceTextBox.Text = "0";
    }

    // Заполнение полей ввода при выборе игры в таблице
    private void GameList_SelectedIndexChanged(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0 || index >= games.Count)
        {
            return;
        }

        Game selected = games[index];
        titleTextBox.Text = selected.Title;
        devTextBox.Text = selected.Developer;
        priceTextBox.Text = selected.BasePrice.ToString("F2");

        if (selected is SinglePlayerGame single)
        {
            gameTypeComboBox.SelectedIndex = 0;
            storyHoursTextBox.Text = single.StoryHours.ToString();
            hasDlcCheckBox.Checked = single.HasDlc;
            dlcPriceTextBox.Text = single.DlcPrice.ToString("F2");
            dlcPriceTextBox.Enabled = single.HasDlc;
        }
        else if (selected is MultiplayerGame multi)
        {
            gameTypeComboBox.SelectedIndex = 1;
            maxPlayersTextBox.Text = multi.MaxPlayers.ToString();
            serverRegionComboBox.Text = multi.ServerRegion;
            battlePassCheckBox.Checked = multi.HasBattlePass;
            battlePassPriceTextBox.Text = multi.BattlePassPrice.ToString("F2");
            battlePassPriceTextBox.Enabled = multi.HasBattlePass;
        }
    }

    // --- Обработчики базового CRUD ---

    // 1. CREATE: Добавление новой игры
    private void AddButton_Click(object? sender, EventArgs e)
    {
        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        string title = titleTextBox.Text.Trim();
        string dev = devTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(dev))
        {
            MessageBox.Show("Заполните название и разработчика.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(priceTextBox.Text, out double basePrice) || !double.IsFinite(basePrice) || basePrice < 0)
        {
            MessageBox.Show("Введите корректную базовую цену (число >= 0).", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Game newGame;
        try
        {
            if (gameTypeComboBox.SelectedIndex == 0) // Одиночная игра
            {
                if (!int.TryParse(storyHoursTextBox.Text, out int hours) || hours <= 0)
                {
                    MessageBox.Show("Время прохождения должно быть положительным числом.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double dlcPrice = 0.0;
                if (hasDlcCheckBox.Checked && (!double.TryParse(dlcPriceTextBox.Text, out dlcPrice) || !double.IsFinite(dlcPrice) || dlcPrice < 0))
                {
                    MessageBox.Show("Цена DLC должна быть неотрицательным числом.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                newGame = new SinglePlayerGame(title, dev, basePrice, hours, hasDlcCheckBox.Checked, dlcPrice);
            }
            else // Сетевая игра
            {
                if (!int.TryParse(maxPlayersTextBox.Text, out int players) || players < 2)
                {
                    MessageBox.Show("В сетевой игре должно быть не менее 2 игроков.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string region = serverRegionComboBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(region))
                {
                    MessageBox.Show("Укажите регион сервера.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double bpPrice = 0.0;
                if (battlePassCheckBox.Checked && (!double.TryParse(battlePassPriceTextBox.Text, out bpPrice) || !double.IsFinite(bpPrice) || bpPrice < 0))
                {
                    MessageBox.Show("Цена Battle Pass должна быть неотрицательным числом.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                newGame = new MultiplayerGame(title, dev, basePrice, players, region, battlePassCheckBox.Checked, bpPrice);
            }

            // Сохранение в базу данных с генерацией ID
            database.AddGame(newGame);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении игры: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        games.Add(newGame);
        RefreshGameList();
        SelectedGameIndex = games.Count - 1;
        MessageBox.Show("Игра успешно добавлена в базу данных!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // 2. UPDATE: Редактирование выбранной игры (использует методы Game.Rename и Game.ChangeDeveloper)
    private void EditButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Сначала выберите игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Game original = games[index];

        string title = titleTextBox.Text.Trim();
        string dev = devTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(dev))
        {
            MessageBox.Show("Название и разработчик не могут быть пустыми.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(priceTextBox.Text, out double basePrice) || !double.IsFinite(basePrice) || basePrice < 0)
        {
            MessageBox.Show("Введите корректную цену.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Game updated;
        try
        {
            if (original is SinglePlayerGame origSingle)
            {
                if (gameTypeComboBox.SelectedIndex != 0)
                {
                    MessageBox.Show("Смена типа существующей игры не поддерживается.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    gameTypeComboBox.SelectedIndex = 0;
                    return;
                }

                if (!int.TryParse(storyHoursTextBox.Text, out int hours) || hours <= 0)
                {
                    MessageBox.Show("Время прохождения должно быть положительным.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double dlcPrice = 0.0;
                if (hasDlcCheckBox.Checked && (!double.TryParse(dlcPriceTextBox.Text, out dlcPrice) || !double.IsFinite(dlcPrice) || dlcPrice < 0))
                {
                    MessageBox.Show("Цена DLC должна быть неотрицательной.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var copy = new SinglePlayerGame(origSingle);
                copy.Rename(title);
                copy.ChangeDeveloper(dev);
                copy.BasePrice = basePrice;
                copy.StoryHours = hours;
                copy.HasDlc = hasDlcCheckBox.Checked;
                copy.DlcPrice = dlcPrice;
                updated = copy;
            }
            else if (original is MultiplayerGame origMulti)
            {
                if (gameTypeComboBox.SelectedIndex != 1)
                {
                    MessageBox.Show("Смена типа существующей игры не поддерживается.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    gameTypeComboBox.SelectedIndex = 1;
                    return;
                }

                if (!int.TryParse(maxPlayersTextBox.Text, out int players) || players < 2)
                {
                    MessageBox.Show("Игроков должно быть не менее 2.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string region = serverRegionComboBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(region))
                {
                    MessageBox.Show("Укажите регион сервера.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double bpPrice = 0.0;
                if (battlePassCheckBox.Checked && (!double.TryParse(battlePassPriceTextBox.Text, out bpPrice) || !double.IsFinite(bpPrice) || bpPrice < 0))
                {
                    MessageBox.Show("Цена Battle Pass должна быть неотрицательной.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var copy = new MultiplayerGame(origMulti);
                copy.Rename(title);
                copy.ChangeDeveloper(dev);
                copy.BasePrice = basePrice;
                copy.MaxPlayers = players;
                copy.ServerRegion = region;
                copy.HasBattlePass = battlePassCheckBox.Checked;
                copy.BattlePassPrice = bpPrice;
                updated = copy;
            }
            else
            {
                return;
            }

            updated.Id = original.Id;
            // Синхронизация изменений с БД
            database.UpdateGame(updated);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось обновить запись в БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Обновляем оригинальный объект в памяти только после успешной записи в БД
        original.Rename(updated.Title);
        original.ChangeDeveloper(updated.Developer);
        original.BasePrice = updated.BasePrice;

        if (original is SinglePlayerGame targetSingle && updated is SinglePlayerGame sourceSingle)
        {
            targetSingle.StoryHours = sourceSingle.StoryHours;
            targetSingle.HasDlc = sourceSingle.HasDlc;
            targetSingle.DlcPrice = sourceSingle.DlcPrice;
        }
        else if (original is MultiplayerGame targetMulti && updated is MultiplayerGame sourceMulti)
        {
            targetMulti.MaxPlayers = sourceMulti.MaxPlayers;
            targetMulti.ServerRegion = sourceMulti.ServerRegion;
            targetMulti.HasBattlePass = sourceMulti.HasBattlePass;
            targetMulti.BattlePassPrice = sourceMulti.BattlePassPrice;
        }

        RefreshGameList();
        SelectedGameIndex = index;
        MessageBox.Show("Изменения успешно сохранены в БД!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // 3. DELETE: Удаление выбранной игры
    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Сначала выберите игру для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Game selected = games[index];
        var confirm = MessageBox.Show(
            $"Вы действительно хотите удалить игру '{selected.Title}' (ID {selected.Id}) из базы данных?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            database.DeleteGame(selected.Id);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось удалить игру из БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        games.RemoveAt(index);
        RefreshGameList();
        ClearInputFields();
    }

    // 4. Клонирование игры (демонстрация конструкторов копирования)
    private void CloneButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Сначала выберите игру для клонирования.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Game original = games[index];
        Game clone;

        try
        {
            clone = original switch
            {
                SinglePlayerGame single => new SinglePlayerGame(single),
                MultiplayerGame multi => new MultiplayerGame(multi),
                _ => throw new InvalidOperationException("Неизвестный тип игры.")
            };

            clone.Rename(clone.Title + " (Копия)");
            database.AddGame(clone);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось создать копию: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        games.Add(clone);
        RefreshGameList();
        SelectedGameIndex = games.Count - 1;
        MessageBox.Show($"Создана копия игры с новым ID {clone.Id}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // 5. READ: Актуализация данных из базы (если значения менялись напрямую в pgAdmin)
    private void ReloadButton_Click(object? sender, EventArgs e)
    {
        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        long? selectedId = SelectedGameIndex >= 0 ? games[SelectedGameIndex].Id : null;
        long? comparisonId = firstGameForComparison?.Id;

        try
        {
            games = database.GetGames();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось загрузить данные из БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        firstGameForComparison = comparisonId.HasValue ? games.Find(g => g.Id == comparisonId.Value) : null;
        RefreshGameList();

        if (selectedId.HasValue)
        {
            SelectedGameIndex = games.FindIndex(g => g.Id == selectedId.Value);
            if (SelectedGameIndex < 0)
            {
                ClearInputFields();
            }
        }
        else
        {
            ClearInputFields();
        }
    }

    // 6. Подробная информация об объекте (полиморфизм: вызов методов базового типа Game)
    private void InfoButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Сначала выберите игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Game selected = games[index];

        string info =
            $"[ID]: {selected.Id}\n" +
            $"[Тип объекта]: {selected.Type()}\n" +
            $"[Краткая информация]: {selected.ShortInfo()}\n" +
            $"[Полное описание]: {selected.Description()}\n" +
            $"[Особенность]: {selected.Feature()}";

        if (selected is SinglePlayerGame single)
        {
            info += $"\n[Длинная история (>30 ч)]: {(single.IsLongStory() ? "Да" : "Нет")}";
            info += $"\n[Итоговая стоимость с DLC]: {single.CalculateTotalPrice():F2} руб.";
        }
        else if (selected is MultiplayerGame multi)
        {
            info += $"\n[Масштабный онлайн (32+)]: {(multi.IsMassiveOnline() ? "Да" : "Нет")}";
            info += $"\n[Регион сервера]: {multi.ServerRegion}";
            info += $"\n[Боевой пропуск]: {(multi.HasBattlePass ? $"Включен ({multi.BattlePassPrice:F2} руб.)" : "Отсутствует")}";
            info += $"\n[Итоговая стоимость]: {multi.CalculateTotalPrice():F2} руб.";
        }

        MessageBox.Show(info, $"Карточка игры: {selected.Title}", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // 7. Полиморфное изменение ключевого свойства (Game.ChangeProperty + запись в БД)
    private void ChangePropButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Сначала выберите игру.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Game selected = games[index];
        Game changedGame = selected switch
        {
            SinglePlayerGame single => new SinglePlayerGame(single),
            MultiplayerGame multi => new MultiplayerGame(multi),
            _ => throw new InvalidOperationException("Неизвестный тип игры.")
        };

        try
        {
            changedGame.Id = selected.Id;
            // Вызов полиморфного метода модели на копии
            changedGame.ChangeProperty();

            // Синхронизация изменения с БД
            database.UpdateGame(changedGame);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при вызове ChangeProperty: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Применяем к объекту в списке после подтверждения от БД
        selected.ChangeProperty();
        RefreshGameList();
        SelectedGameIndex = index;
    }

    // 8. Восстановление исходной цены (Game.Restore + запись в БД)
    private void RestoreButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Сначала выберите игру.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Game selected = games[index];
        Game changedGame = selected switch
        {
            SinglePlayerGame single => new SinglePlayerGame(single),
            MultiplayerGame multi => new MultiplayerGame(multi),
            _ => throw new InvalidOperationException("Неизвестный тип игры.")
        };

        try
        {
            changedGame.Id = selected.Id;
            changedGame.Restore();
            database.UpdateGame(changedGame);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка восстановления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        selected.Restore();
        RefreshGameList();
        SelectedGameIndex = index;
        MessageBox.Show("Начальная цена игры восстановлена и сохранена в БД!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // 9. Сравнение разработчиков двух игр (Game.IsSameDeveloper)
    private void SelectFirstButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Выберите первую игру в таблице.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        firstGameForComparison = games[index];
        MessageBox.Show($"Первая игра выбрана для сравнения:\n{firstGameForComparison.ShortInfo()}", "Сравнение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CompareButton_Click(object? sender, EventArgs e)
    {
        if (firstGameForComparison == null || !games.Contains(firstGameForComparison))
        {
            firstGameForComparison = null;
            MessageBox.Show("Сначала нажмите 'Выбрать для сравнения' на первой игре.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Теперь выберите вторую игру в списке.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Game secondGame = games[index];
        if (ReferenceEquals(firstGameForComparison, secondGame))
        {
            MessageBox.Show("Выберите другую игру (нельзя сравнивать игру саму с собой).", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool same = firstGameForComparison.IsSameDeveloper(secondGame);
        string verdict = same
            ? "У игр ОДИНАКОВЫЙ разработчик!"
            : "У игр РАЗНЫЕ разработчики.";

        MessageBox.Show(
            $"Игра 1: {firstGameForComparison.ShortInfo()}\n" +
            $"Игра 2: {secondGame.ShortInfo()}\n\n" +
            $"Результат проверки IsSameDeveloper: {verdict}",
            "Результат сравнения",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // --- Обработчики специфических методов из ЛР1 (через копию модели + одноимённый метод GameDatabase) ---

    // Включение / снятие DLC для одиночной игры (SinglePlayerGame.AddDlc / RemoveDlc -> GameDatabase.AddDlc / RemoveDlc)
    private void ToggleDlcButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0 || games[index] is not SinglePlayerGame single)
        {
            MessageBox.Show("Выберите одиночную игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var changedSingle = new SinglePlayerGame(single);

        try
        {
            if (single.HasDlc)
            {
                // 1. Проверка и вызов метода модели
                changedSingle.RemoveDlc();
                // 2. Выполнение SQL-операции в GameDatabase с возвратом результата из БД
                int newHours = database.RemoveDlc(single.Id);

                // 3. Обновление объекта в памяти значением из БД
                single.HasDlc = false;
                single.DlcPrice = 0.0;
                single.StoryHours = newHours;
            }
            else
            {
                double priceToAdd = 499.0;
                if (double.TryParse(dlcPriceTextBox.Text, out double customPrice) && double.IsFinite(customPrice) && customPrice > 0)
                {
                    priceToAdd = customPrice;
                }

                // 1. Проверка и вызов метода модели
                changedSingle.AddDlc(priceToAdd);
                // 2. Выполнение SQL-операции в GameDatabase с возвратом результата из БД
                var (newHours, newDlcPrice) = database.AddDlc(single.Id, priceToAdd);

                // 3. Обновление объекта в памяти значениями из БД
                single.HasDlc = true;
                single.DlcPrice = newDlcPrice;
                single.StoryHours = newHours;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка операции с DLC: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        RefreshGameList();
        SelectedGameIndex = index;
    }

    // Расчет дней прохождения (вычисление в коде: SinglePlayerGame.CalculateCompletionDays)
    private void CalcDaysButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0 || games[index] is not SinglePlayerGame single)
        {
            MessageBox.Show("Выберите одиночную игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(hoursPerDayTextBox.Text, out double hoursPerDay) || !double.IsFinite(hoursPerDay) || hoursPerDay <= 0)
        {
            MessageBox.Show("Введите количество часов игры в день (> 0).", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int days = single.CalculateCompletionDays(hoursPerDay);
        MessageBox.Show(
            $"Игра: {single.Title}\n" +
            $"Длительность сюжета: {single.StoryHours} ч.\n" +
            $"Интенсивность: {hoursPerDay} ч/день\n\n" +
            $"Потребуется дней для прохождения: {days} дн.",
            "Расчет времени прохождения",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // Расчет цены комплекта со скидкой на DLC (вычисление в коде: SinglePlayerGame.CalculateBundlePrice)
    private void CalcBundleButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0 || games[index] is not SinglePlayerGame single)
        {
            MessageBox.Show("Выберите одиночную игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(dlcDiscountTextBox.Text, out double discount) || !double.IsFinite(discount) || discount < 0 || discount > 100)
        {
            MessageBox.Show("Введите скидку от 0 до 100%.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        double bundlePrice = single.CalculateBundlePrice(discount);
        MessageBox.Show(
            $"Игра: {single.Title}\n" +
            $"Базовая цена: {single.BasePrice:F2} руб.\n" +
            $"DLC к покупке: {(single.HasDlc ? single.DlcPrice.ToString("F2") + " руб." : "нет")}\n" +
            $"Скидка на DLC: {discount}%\n\n" +
            $"Итоговая цена бандла: {bundlePrice:F2} руб.",
            "Расчет цены бандла",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // Смена региона серверов (MultiplayerGame.SwitchRegion -> GameDatabase.SwitchRegion)
    private void SwitchRegionButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0 || games[index] is not MultiplayerGame multi)
        {
            MessageBox.Show("Выберите сетевую игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var changedMulti = new MultiplayerGame(multi);

        try
        {
            // 1. Вызов метода модели
            changedMulti.SwitchRegion();
            // 2. Переключение региона прямо в SQL с RETURNING
            string newRegion = database.SwitchRegion(multi.Id);
            // 3. Обновление объекта в памяти
            multi.ServerRegion = newRegion;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка смены региона: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        RefreshGameList();
        SelectedGameIndex = index;
    }

    // Переключение Battle Pass (MultiplayerGame.ToggleBattlePass -> GameDatabase.ToggleBattlePass)
    private void ToggleBpButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0 || games[index] is not MultiplayerGame multi)
        {
            MessageBox.Show("Выберите сетевую игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var changedMulti = new MultiplayerGame(multi);
        double bpPrice = 790.0;
        if (!multi.HasBattlePass && double.TryParse(battlePassPriceTextBox.Text, out double customPrice) && double.IsFinite(customPrice) && customPrice > 0)
        {
            bpPrice = customPrice;
        }

        try
        {
            // 1. Вызов метода модели
            changedMulti.ToggleBattlePass(bpPrice);
            // 2. Переключение в БД с возвратом актуального статуса и цены
            var (newHasBp, newBpPrice) = database.ToggleBattlePass(multi.Id, bpPrice);

            // 3. Обновление объекта в памяти
            multi.HasBattlePass = newHasBp;
            multi.BattlePassPrice = newBpPrice;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка переключения Battle Pass: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        RefreshGameList();
        SelectedGameIndex = index;
    }

    // Расчет оптовой покупки нескольких копий (вычисление в коде: MultiplayerGame.CalculateBulkPrice)
    private void CalcBulkButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0 || games[index] is not MultiplayerGame multi)
        {
            MessageBox.Show("Выберите сетевую игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(bulkCopiesTextBox.Text, out int copies) || copies <= 0)
        {
            MessageBox.Show("Введите положительное число копий.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(bulkDiscountTextBox.Text, out double discount) || !double.IsFinite(discount) || discount < 0 || discount > 100)
        {
            MessageBox.Show("Введите скидку от 0 до 100%.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        double bulkPrice = multi.CalculateBulkPrice(copies, discount);
        MessageBox.Show(
            $"Игра: {multi.Title}\n" +
            $"Цена за одну копию: {multi.BasePrice:F2} руб.\n" +
            $"Количество копий: {copies}\n" +
            $"Групповая скидка: {discount}%\n\n" +
            $"Итоговая цена пакета: {bulkPrice:F2} руб.",
            "Расчет оптовой покупки",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // Расчет количества сквадов (вычисление в коде: MultiplayerGame.CalculateTeamsCount)
    private void CalcTeamsButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0 || games[index] is not MultiplayerGame multi)
        {
            MessageBox.Show("Выберите сетевую игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(teamSizeTextBox.Text, out int teamSize) || teamSize <= 0)
        {
            MessageBox.Show("Введите размер команды (> 0).", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int teams = multi.CalculateTeamsCount(teamSize);
        MessageBox.Show(
            $"Игра: {multi.Title}\n" +
            $"Вместимость сервера: {multi.MaxPlayers} игроков\n" +
            $"Размер одного сквада: {teamSize} чел.\n\n" +
            $"Поместится полных команд: {teams}",
            "Расчет сквадов",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // Применение скидки (Game.ApplyDiscount -> GameDatabase.ApplyDiscount)
    private void ApplyDiscountButton_Click(object? sender, EventArgs e)
    {
        int index = SelectedGameIndex;
        if (index < 0)
        {
            MessageBox.Show("Сначала выберите игру в таблице.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (!double.TryParse(discountPercentTextBox.Text, out double percent) || !double.IsFinite(percent) || percent <= 0 || percent > 100)
        {
            MessageBox.Show("Введите процент скидки от 1 до 100%.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Game selected = games[index];
        Game changedGame = selected switch
        {
            SinglePlayerGame single => new SinglePlayerGame(single),
            MultiplayerGame multi => new MultiplayerGame(multi),
            _ => throw new InvalidOperationException("Неизвестный тип игры.")
        };

        try
        {
            // 1. Вызов метода базового класса на копии (проверка логики ООП)
            changedGame.ApplyDiscount(percent);
            // 2. Выполнение расчёта и сохранения скидки прямо в SQL в GameDatabase
            double newPrice = database.ApplyDiscount(selected.Id, percent);
            // 3. Обновление объекта в памяти ценой из БД
            selected.BasePrice = newPrice;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка применения скидки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        RefreshGameList();
        SelectedGameIndex = index;
        MessageBox.Show($"Скидка {percent}% применена! Новая цена: {selected.BasePrice:F2} руб. (сохранено в БД)", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Перерисовка строк в DataGridView
    private void RefreshGameList()
    {
        gameList.SelectionChanged -= GameList_SelectedIndexChanged;

        try
        {
            gameList.Rows.Clear();

            foreach (Game game in games)
            {
                string details = "—";
                string extraInfo = "—";

                if (game is SinglePlayerGame single)
                {
                    details = $"{single.StoryHours} ч. сюжета";
                    if (single.HasDlc)
                    {
                        extraInfo = $"+{single.DlcPrice:F2} (DLC)";
                    }
                }
                else if (game is MultiplayerGame multi)
                {
                    details = $"{multi.MaxPlayers} игр., {multi.ServerRegion}";
                    if (multi.HasBattlePass)
                    {
                        extraInfo = $"+{multi.BattlePassPrice:F2} (Pass)";
                    }
                }

                gameList.Rows.Add(
                    game.Id,
                    game.Title,
                    game.Developer,
                    game.Type(),
                    details,
                    $"{game.BasePrice:F2} руб.",
                    extraInfo,
                    $"{game.CalculateTotalPrice():F2} руб.");
            }

            SelectedGameIndex = -1;
        }
        finally
        {
            gameList.SelectionChanged += GameList_SelectedIndexChanged;
        }
    }
}
