using UI.Controls;

namespace UI;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelSidebar;
    private Panel panelHeader;
    private Panel panelContent;
    private Label labelApplicationName;
    private Label labelApplicationSubtitle;
    private Label labelPageTitle;
    private Button buttonNavCompetitions;
    private Button buttonNavClubs;
    private Button buttonNavClubManagement;
    private Button buttonNavPlayers;
    private Button buttonNavPlayerManagement;
    private Button buttonNavTransfers;
    private Button buttonNavMatches;
    private Panel panelCompetitions;
    private Panel panelClubs;
    private Panel panelClubManagement;
    private Panel panelPlayers;
    private Panel panelPlayerManagement;
    private Panel panelTransfers;
    private Panel panelMatches;
    private DataGridView dataGridViewCompetitions;
    private DataGridView dataGridViewClubs;
    private DataGridView dataGridViewPlayers;
    private DataGridView dataGridViewTransfers;
    private DataGridView dataGridViewClubSquad;
    private Label labelCompetitionPage;
    private Label labelClubPage;
    private Label labelPlayerPage;
    private Label labelTransferPage;
    private Label labelClubSquadPage;
    private Button buttonCompetitionPrevious;
    private Button buttonCompetitionNext;
    private Button buttonClubPrevious;
    private Button buttonClubNext;
    private Button buttonPlayerPrevious;
    private Button buttonPlayerNext;
    private Button buttonTransferPrevious;
    private Button buttonTransferNext;
    private Button buttonClubSquadPrevious;
    private Button buttonClubSquadNext;
    private Button buttonAddCompetition;
    private Button buttonAddClub;
    private Button buttonAddPlayer;
    private Button buttonAddTransfer;
    private Button buttonAddMatch;
    private Button buttonCancelGame;
    private ComboBox comboBoxClubManagement;
    private ComboBox comboBoxPlayerManagement;
    private ComboBox comboBoxStadium;
    private TextBox textBoxCompetitionSearch;
    private ComboBox comboBoxCompetitionCountry;
    private TextBox textBoxClubSearch;
    private ComboBox comboBoxClubCompetition;
    private ComboBox comboBoxClubStadiumFilter;
    private TextBox textBoxPlayerSearch;
    private ComboBox comboBoxPlayerClubFilter;
    private ComboBox comboBoxPlayerPositionFilter;
    private TextBox textBoxTransferSearch;
    private ComboBox comboBoxTransferSeason;
    private ComboBox comboBoxCalendarMode;
    private ComboBox comboBoxCalendarTarget;
    private ComboBox comboBoxCalendarMonth;
    private ComboBox comboBoxCalendarGame;
    private TextBox textBoxCoach;
    private TextBox textBoxAgent;
    private DateTimePicker dateTimePickerContract;
    private Button buttonSavePlayerAgent;
    private Button buttonExtendContract;
    private ScottPlot.FormsPlot formsPlotValuations;
    private BufferedTableLayoutPanel calendarTable;
    private Button buttonSaveClubSettings;
    private Button buttonReleasePlayer;
    private Button buttonAssignPlayer;
    private ComboBox comboBoxFreePlayer;
    private ComboBox comboBoxAssignedPlayerPosition;
    private Label labelClubManagementInfo;
    private Label labelPositionCounts;
    private Label labelPlayerManagementName;
    private Label labelPlayerManagementProfile;
    private Label labelPlayerDetails;
    private Label labelCalendarTitle;
    private Label labelCalendarGame;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        panelSidebar = new Panel();
        labelApplicationName = new Label();
        labelApplicationSubtitle = new Label();
        panelHeader = new Panel();
        labelPageTitle = new Label();
        panelContent = new Panel();
        buttonNavCompetitions = CreateNavigationButton("Змагання", buttonNavCompetitions_Click);
        buttonNavClubs = CreateNavigationButton("Клуби", buttonNavClubs_Click);
        buttonNavClubManagement = CreateNavigationButton("Управління клубами", buttonNavClubManagement_Click);
        buttonNavPlayers = CreateNavigationButton("Гравці", buttonNavPlayers_Click);
        buttonNavPlayerManagement = CreateNavigationButton("Управління гравцями", buttonNavPlayerManagement_Click);
        buttonNavTransfers = CreateNavigationButton("Трансфери", buttonNavTransfers_Click);
        buttonNavMatches = CreateNavigationButton("Матчі та календар", buttonNavMatches_Click);
        panelCompetitions = CreatePage();
        panelClubs = CreatePage();
        panelClubManagement = CreatePage();
        panelPlayers = CreatePage();
        panelPlayerManagement = CreatePage();
        panelTransfers = CreatePage();
        panelMatches = CreatePage();
        dataGridViewCompetitions = CreateGrid();
        dataGridViewClubs = CreateGrid();
        dataGridViewPlayers = CreateGrid();
        dataGridViewTransfers = CreateGrid();
        dataGridViewClubSquad = CreateGrid();
        labelCompetitionPage = CreatePageLabel();
        labelClubPage = CreatePageLabel();
        labelPlayerPage = CreatePageLabel();
        labelTransferPage = CreatePageLabel();
        labelClubSquadPage = CreatePageLabel();
        buttonCompetitionPrevious = CreatePagingButton("Назад", buttonPreviousPage_Click);
        buttonCompetitionNext = CreatePagingButton("Вперед", buttonNextPage_Click);
        buttonClubPrevious = CreatePagingButton("Назад", buttonPreviousPage_Click);
        buttonClubNext = CreatePagingButton("Вперед", buttonNextPage_Click);
        buttonPlayerPrevious = CreatePagingButton("Назад", buttonPreviousPage_Click);
        buttonPlayerNext = CreatePagingButton("Вперед", buttonNextPage_Click);
        buttonTransferPrevious = CreatePagingButton("Назад", buttonPreviousPage_Click);
        buttonTransferNext = CreatePagingButton("Вперед", buttonNextPage_Click);
        buttonClubSquadPrevious = CreatePagingButton("Назад", buttonPreviousPage_Click);
        buttonClubSquadNext = CreatePagingButton("Вперед", buttonNextPage_Click);
        buttonAddCompetition = CreatePrimaryButton("+  Додати змагання", buttonAddCompetition_Click);
        buttonAddClub = CreatePrimaryButton("+  Додати клуб", buttonAddClub_Click);
        buttonAddPlayer = CreatePrimaryButton("+  Додати гравця", buttonAddPlayer_Click);
        buttonAddTransfer = CreatePrimaryButton("+  Додати трансфер", buttonAddTransfer_Click);
        buttonAddMatch = CreatePrimaryButton("+  Додати матч", buttonAddMatch_Click);
        comboBoxClubManagement = CreateSearchComboBox("Оберіть клуб");
        comboBoxPlayerManagement = CreateSearchComboBox("Оберіть гравця");
        comboBoxStadium = CreateSearchComboBox("Оберіть стадіон");
        textBoxCoach = new TextBox();
        textBoxAgent = new TextBox();
        dateTimePickerContract = new DateTimePicker();
        buttonSavePlayerAgent = new Button();
        buttonExtendContract = new Button();
        formsPlotValuations = new ScottPlot.FormsPlot();
        calendarTable = new BufferedTableLayoutPanel();
        panelSidebar.SuspendLayout();
        panelHeader.SuspendLayout();
        SuspendLayout();
        // 
        // panelSidebar
        // 
        panelSidebar.BackColor = Color.FromArgb(16, 52, 91);
        panelSidebar.Controls.AddRange(new Control[]
        {
            labelApplicationName,
            labelApplicationSubtitle,
            buttonNavCompetitions,
            buttonNavClubs,
            buttonNavClubManagement,
            buttonNavPlayers,
            buttonNavPlayerManagement,
            buttonNavTransfers,
            buttonNavMatches
        });
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Location = new Point(0, 0);
        panelSidebar.Name = "panelSidebar";
        panelSidebar.Padding = new Padding(16, 30, 16, 20);
        panelSidebar.Size = new Size(285, 780);
        panelSidebar.TabIndex = 2;
        // 
        // labelApplicationName
        // 
        labelApplicationName.AutoSize = true;
        labelApplicationName.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
        labelApplicationName.ForeColor = Color.White;
        labelApplicationName.Location = new Point(9, 21);
        labelApplicationName.Name = "labelApplicationName";
        labelApplicationName.Size = new Size(276, 47);
        labelApplicationName.TabIndex = 0;
        labelApplicationName.Text = "FootballTransfer";
        // 
        // labelApplicationSubtitle
        // 
        labelApplicationSubtitle.AutoSize = true;
        labelApplicationSubtitle.ForeColor = Color.FromArgb(204, 222, 240);
        labelApplicationSubtitle.Location = new Point(19, 68);
        labelApplicationSubtitle.Name = "labelApplicationSubtitle";
        labelApplicationSubtitle.Size = new Size(210, 23);
        labelApplicationSubtitle.TabIndex = 1;
        labelApplicationSubtitle.Text = "Футбольний менеджмент";
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.White;
        panelHeader.Controls.Add(labelPageTitle);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(285, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Padding = new Padding(30, 0, 30, 0);
        panelHeader.Size = new Size(1095, 80);
        panelHeader.TabIndex = 1;
        // 
        // labelPageTitle
        // 
        labelPageTitle.AutoSize = true;
        labelPageTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
        labelPageTitle.ForeColor = Color.FromArgb(17, 47, 78);
        labelPageTitle.Location = new Point(60, 21);
        labelPageTitle.Name = "labelPageTitle";
        labelPageTitle.Size = new Size(170, 46);
        labelPageTitle.TabIndex = 0;
        labelPageTitle.Text = "Змагання";
        // 
        // panelContent
        // 
        panelContent.BackColor = Color.FromArgb(243, 246, 250);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Location = new Point(285, 80);
        panelContent.Name = "panelContent";
        panelContent.Padding = new Padding(28, 24, 28, 24);
        panelContent.Size = new Size(1095, 700);
        panelContent.TabIndex = 0;
        panelContent.Controls.AddRange(new Control[]
        {
            panelCompetitions,
            panelClubs,
            panelClubManagement,
            panelPlayers,
            panelPlayerManagement,
            panelTransfers,
            panelMatches
        });

        // 
        // textBoxCoach
        // 
        textBoxCoach.Location = new Point(0, 0);
        textBoxCoach.Name = "textBoxCoach";
        textBoxCoach.Size = new Size(100, 27);
        textBoxCoach.TabIndex = 0;
        // 
        // textBoxAgent
        // 
        textBoxAgent.Location = new Point(0, 0);
        textBoxAgent.Name = "textBoxAgent";
        textBoxAgent.Size = new Size(100, 27);
        textBoxAgent.TabIndex = 0;
        // 
        // dateTimePickerContract
        // 
        dateTimePickerContract.Location = new Point(0, 0);
        dateTimePickerContract.Name = "dateTimePickerContract";
        dateTimePickerContract.Size = new Size(200, 27);
        dateTimePickerContract.TabIndex = 0;
        // 
        // buttonSavePlayerAgent
        // 
        buttonSavePlayerAgent.Location = new Point(0, 0);
        buttonSavePlayerAgent.Name = "buttonSavePlayerAgent";
        buttonSavePlayerAgent.Size = new Size(75, 23);
        buttonSavePlayerAgent.TabIndex = 0;
        // 
        // buttonExtendContract
        // 
        buttonExtendContract.Location = new Point(0, 0);
        buttonExtendContract.Name = "buttonExtendContract";
        buttonExtendContract.Size = new Size(75, 23);
        buttonExtendContract.TabIndex = 0;
        // 
        // formsPlotValuations
        // 
        formsPlotValuations.Location = new Point(0, 0);
        formsPlotValuations.Margin = new Padding(5, 4, 5, 4);
        formsPlotValuations.Name = "formsPlotValuations";
        formsPlotValuations.Size = new Size(534, 461);
        formsPlotValuations.TabIndex = 0;
        // 
        // calendarTable
        // 
        calendarTable.Location = new Point(0, 0);
        calendarTable.Name = "calendarTable";
        calendarTable.Size = new Size(200, 100);
        calendarTable.TabIndex = 0;

        ConfigureNavigationButtons();
        BuildCompetitionPage();
        BuildClubPage();
        BuildClubManagementPage();
        BuildPlayerPage();
        BuildPlayerManagementPage();
        BuildTransferPage();
        BuildMatchPage();
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(1380, 780);
        Controls.Add(panelContent);
        Controls.Add(panelHeader);
        Controls.Add(panelSidebar);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1240, 760);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FootballTransfer";
        panelSidebar.ResumeLayout(false);
        panelSidebar.PerformLayout();
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        ResumeLayout(false);
    }

    private static Panel CreatePage() => new() { BackColor = Color.FromArgb(243, 246, 250), Dock = DockStyle.Fill, Visible = false };

    private static Button CreateNavigationButton(string text, EventHandler handler)
    {
        var button = new Button { BackColor = Color.FromArgb(16, 52, 91), FlatAppearance = { BorderSize = 0 }, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(210, 225, 241), Height = 46, Text = text, TextAlign = ContentAlignment.MiddleLeft, UseVisualStyleBackColor = false };
        button.Click += handler;
        return button;
    }

    private static Button CreatePrimaryButton(string text, EventHandler handler)
    {
        var button = new Button { BackColor = Color.FromArgb(43, 119, 205), FlatAppearance = { BorderSize = 0 }, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Height = 42, Text = text, UseVisualStyleBackColor = false };
        button.Click += handler;
        return button;
    }

    private static Button CreatePagingButton(string text, EventHandler handler)
    {
        var button = new Button { BackColor = Color.White, FlatAppearance = { BorderColor = Color.FromArgb(128, 157, 189) }, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9F), Height = 38, Text = text, Width = 88, UseVisualStyleBackColor = false };
        button.Click += handler;
        return button;
    }

    private static Label CreatePageLabel() => new() { AutoSize = true, ForeColor = Color.FromArgb(83, 101, 122), TextAlign = ContentAlignment.MiddleCenter };

    private static ComboBox CreateSearchComboBox(params string[] items)
    {
        var comboBox = new ComboBox
        {
            AutoCompleteMode = AutoCompleteMode.SuggestAppend,
            AutoCompleteSource = AutoCompleteSource.ListItems,
            DropDownHeight = 300,
            DropDownStyle = ComboBoxStyle.DropDown,
            FormattingEnabled = true,
            Height = 32,
            IntegralHeight = false,
            MaxDropDownItems = 10
        };
        comboBox.Items.AddRange(items);
        comboBox.SelectedIndex = 0;
        return comboBox;
    }

    private static DataGridView CreateGrid() => new()
    {
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        ColumnHeadersHeight = 40,
        MultiSelect = false,
        ReadOnly = true,
        RowHeadersVisible = false,
        RowTemplate = { Height = 38 },
        SelectionMode = DataGridViewSelectionMode.FullRowSelect
    };

    private void ConfigureNavigationButtons()
    {
        Button[] buttons = [buttonNavCompetitions, buttonNavClubs, buttonNavClubManagement, buttonNavPlayers, buttonNavPlayerManagement, buttonNavTransfers, buttonNavMatches];
        var top = 125;
        foreach (var button in buttons)
        {
            button.Location = new Point(8, top);
            button.Name = button.Text.Trim().Replace(" ", string.Empty);
            button.Size = new Size(269, 46);
            top += 54;
        }
    }

    private static TextBox FilterBox(string placeholder)
    {
        return new TextBox { PlaceholderText = placeholder, Size = new Size(280, 30) };
    }

    private static ComboBox FilterCombo(string text) => new ComboBox
    {
        DropDownHeight = 300,
        DropDownStyle = ComboBoxStyle.DropDownList,
        FormattingEnabled = true,
        IntegralHeight = false,
        Items = { text },
        MaxDropDownItems = 10,
        SelectedIndex = 0,
        Size = new Size(195, 30)
    };

    private void AddPaging(Panel page, Label label, Button previous, Button next, int top)
    {
        var tableWidth = page == panelClubManagement ? 616 : 966;
        var start = 4 + (tableWidth - 330) / 2;
        previous.Location = new Point(start, top);
        label.Location = new Point(start + 102, top + 10);
        next.Location = new Point(start + 260, top);
        page.Controls.AddRange(new Control[] { label, previous, next });
    }

    private void BuildCompetitionPage()
    {
        textBoxCompetitionSearch = FilterBox("Назва або код змагання");
        comboBoxCompetitionCountry = FilterCombo("Усі країни");
        textBoxCompetitionSearch.Location = new Point(4, 40); comboBoxCompetitionCountry.Location = new Point(298, 40);
        buttonAddCompetition.Location = new Point(760, 35); buttonAddCompetition.Size = new Size(210, 42);
        dataGridViewCompetitions.Location = new Point(4, 94); dataGridViewCompetitions.Size = new Size(966, 416); dataGridViewCompetitions.Name = "dataGridViewCompetitions";
        dataGridViewCompetitions.Columns.Add("Code", "Код"); dataGridViewCompetitions.Columns.Add("Name", "Змагання"); dataGridViewCompetitions.Columns.Add("Country", "Країна"); dataGridViewCompetitions.Columns.Add("Clubs", "Клубів");
        dataGridViewCompetitions.CellDoubleClick += dataGridViewCompetitions_CellDoubleClick;
        panelCompetitions.Controls.AddRange(new Control[] { textBoxCompetitionSearch, comboBoxCompetitionCountry, buttonAddCompetition, dataGridViewCompetitions });
        panelCompetitions.Controls.Add(new Label { AutoSize = true, ForeColor = Color.FromArgb(83, 101, 122), Location = new Point(4, 522), Text = "Щоб переглянути склад учасників, двічі натисніть рядок змагання." });
        AddPaging(panelCompetitions, labelCompetitionPage, buttonCompetitionPrevious, buttonCompetitionNext, 555);
    }

    private void BuildClubPage()
    {
        textBoxClubSearch = FilterBox("Назва або код клубу"); comboBoxClubCompetition = FilterCombo("Усі змагання"); comboBoxClubStadiumFilter = FilterCombo("Усі стадіони");
        textBoxClubSearch.Location = new Point(4, 40); comboBoxClubCompetition.Location = new Point(298, 40); comboBoxClubStadiumFilter.Location = new Point(501, 40); buttonAddClub.Location = new Point(760, 35); buttonAddClub.Size = new Size(210, 42);
        dataGridViewClubs.Location = new Point(4, 94); dataGridViewClubs.Size = new Size(966, 416); dataGridViewClubs.Name = "dataGridViewClubs";
        dataGridViewClubs.Columns.Add("Name", "Клуб"); dataGridViewClubs.Columns.Add("Competition", "Змагання"); dataGridViewClubs.Columns.Add("Stadium", "Стадіон"); dataGridViewClubs.Columns.Add("Coach", "Тренер");
        panelClubs.Controls.AddRange(new Control[] { textBoxClubSearch, comboBoxClubCompetition, comboBoxClubStadiumFilter, buttonAddClub, dataGridViewClubs });
        AddPaging(panelClubs, labelClubPage, buttonClubPrevious, buttonClubNext, 530);
    }

    private void BuildClubManagementPage()
    {
        var selectLabel = new Label { AutoSize = true, Location = new Point(4, 8), Text = "Оберіть клуб для управління" };
        comboBoxClubManagement.Location = new Point(4, 36); comboBoxClubManagement.Size = new Size(320, 30);
        labelClubManagementInfo = new Label { AutoSize = true, Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold), ForeColor = Color.FromArgb(24, 54, 86), Location = new Point(4, 94), Text = "Shakhtar Donetsk  •  Premier Liga" };
        var settings = new GroupBox { Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Location = new Point(4, 133), Size = new Size(466, 134), Text = "Дані клубу" };
        var coachLabel = new Label { AutoSize = true, Font = Font, Location = new Point(16, 31), Text = "Тренер" }; textBoxCoach.Font = Font; textBoxCoach.Location = new Point(16, 55); textBoxCoach.Size = new Size(200, 30); textBoxCoach.Text = "Arda Turan";
        var stadiumLabel = new Label { AutoSize = true, Font = Font, Location = new Point(232, 31), Text = "Стадіон" }; comboBoxStadium.Font = Font; comboBoxStadium.Location = new Point(232, 55); comboBoxStadium.Size = new Size(216, 30);
        buttonSaveClubSettings = CreatePrimaryButton("Зберегти зміни", buttonSaveClubSettings_Click); buttonSaveClubSettings.Location = new Point(297, 91); buttonSaveClubSettings.Size = new Size(151, 32); settings.Controls.AddRange(new Control[] { coachLabel, textBoxCoach, stadiumLabel, comboBoxStadium, buttonSaveClubSettings });
        var squadLabel = new Label { AutoSize = true, Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold), Location = new Point(4, 289), Text = "Поточний склад і позиції" };
        buttonReleasePlayer = CreatePrimaryButton("Звільнити зі складу", buttonReleasePlayer_Click); buttonReleasePlayer.Location = new Point(451, 278); buttonReleasePlayer.Size = new Size(169, 32);
        dataGridViewClubSquad.Location = new Point(4, 318); dataGridViewClubSquad.Size = new Size(616, 250); dataGridViewClubSquad.Name = "dataGridViewClubSquad";
        dataGridViewClubSquad.Columns.Add("Player", "Гравець"); dataGridViewClubSquad.Columns.Add("Position", "Позиція"); dataGridViewClubSquad.Columns.Add("Contract", "Контракт до");
        dataGridViewClubSquad.CellDoubleClick += dataGridViewClubSquad_CellDoubleClick;
        var positions = new GroupBox { Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Location = new Point(644, 133), Size = new Size(326, 134), Text = "Склад за позиціями" };
        labelPositionCounts = new Label { AutoSize = true, Font = Font, Location = new Point(16, 30), Text = "Воротарі: 3     Захисники: 9\r\nПівзахисники: 10     Нападники: 3" };
        positions.Controls.Add(labelPositionCounts);
        var assign = new GroupBox { Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Location = new Point(644, 318), Size = new Size(326, 239), Text = "Додати вільного гравця до клубу" };
        comboBoxFreePlayer = CreateSearchComboBox("Оберіть гравця без клубу", "Free Agent"); comboBoxFreePlayer.Font = Font; comboBoxFreePlayer.Location = new Point(16, 37); comboBoxFreePlayer.Size = new Size(292, 30);
        comboBoxAssignedPlayerPosition = CreateSearchComboBox("Позиція", "Goalkeeper", "Centre-Back", "Attacking Midfield", "Centre-Forward"); comboBoxAssignedPlayerPosition.Font = Font; comboBoxAssignedPlayerPosition.Location = new Point(16, 82); comboBoxAssignedPlayerPosition.Size = new Size(292, 30);
        buttonAssignPlayer = CreatePrimaryButton("Додати до складу", buttonAssignPlayer_Click); buttonAssignPlayer.Location = new Point(16, 137); buttonAssignPlayer.Size = new Size(170, 36); assign.Controls.AddRange(new Control[] { comboBoxFreePlayer, comboBoxAssignedPlayerPosition, buttonAssignPlayer });
        panelClubManagement.Controls.AddRange(new Control[] { selectLabel, comboBoxClubManagement, labelClubManagementInfo, settings, squadLabel, buttonReleasePlayer, dataGridViewClubSquad, positions, assign });
        AddPaging(panelClubManagement, labelClubSquadPage, buttonClubSquadPrevious, buttonClubSquadNext, 582);
    }

    private void BuildPlayerPage()
    {
        textBoxPlayerSearch = FilterBox("Ім’я або прізвище"); comboBoxPlayerClubFilter = FilterCombo("Усі клуби"); comboBoxPlayerPositionFilter = FilterCombo("Усі позиції");
        textBoxPlayerSearch.Location = new Point(4, 40); comboBoxPlayerClubFilter.Location = new Point(298, 40); comboBoxPlayerPositionFilter.Location = new Point(501, 40); buttonAddPlayer.Location = new Point(760, 35); buttonAddPlayer.Size = new Size(210, 42);
        dataGridViewPlayers.Location = new Point(4, 94); dataGridViewPlayers.Size = new Size(966, 416); dataGridViewPlayers.Name = "dataGridViewPlayers";
        dataGridViewPlayers.Columns.Add("Player", "Гравець"); dataGridViewPlayers.Columns.Add("Club", "Клуб"); dataGridViewPlayers.Columns.Add("Position", "Позиція"); dataGridViewPlayers.Columns.Add("Contract", "Контракт до");
        panelPlayers.Controls.AddRange(new Control[] { textBoxPlayerSearch, comboBoxPlayerClubFilter, comboBoxPlayerPositionFilter, buttonAddPlayer, dataGridViewPlayers });
        AddPaging(panelPlayers, labelPlayerPage, buttonPlayerPrevious, buttonPlayerNext, 530);
    }

    private void BuildPlayerManagementPage()
    {
        var selectLabel = new Label { AutoSize = true, Location = new Point(4, 8), Text = "Оберіть гравця для управління" };
        comboBoxPlayerManagement.Location = new Point(4, 36); comboBoxPlayerManagement.Size = new Size(330, 30);
        labelPlayerManagementName = new Label { AutoSize = true, Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold), ForeColor = Color.FromArgb(24, 54, 86), Location = new Point(4, 88), Text = "Georgiy Sudakov" };
        labelPlayerManagementProfile = new Label { AutoSize = true, ForeColor = Color.FromArgb(83, 101, 122), Location = new Point(5, 125), Text = "Attacking Midfield  •  Shakhtar Donetsk  •  177 см" };
        var details = new GroupBox { Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Location = new Point(650, 88), Size = new Size(320, 116), Text = "Відомості про гравця" };
        labelPlayerDetails = new Label { AutoSize = true, Font = Font, Location = new Point(16, 28), Text = "Дата народження: 01.09.2002\r\nРобоча нога: права\r\nПідпозиція: Central Midfield" };
        details.Controls.Add(labelPlayerDetails);
        var chart = new GroupBox { Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Location = new Point(4, 164), Size = new Size(620, 330), Text = "Динаміка ринкової вартості" };
        formsPlotValuations.Dock = DockStyle.Fill;
        formsPlotValuations.Name = "formsPlotValuations";
        chart.Controls.Add(formsPlotValuations);
        var valuation = CreatePrimaryButton("+  Додати нову оцінку", buttonAddValuation_Click); valuation.Location = new Point(650, 222); valuation.Size = new Size(220, 38);
        var contract = new GroupBox { Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Location = new Point(650, 280), Size = new Size(320, 250), Text = "Агент і контракт" };
        var agentLabel = new Label { AutoSize = true, Font = Font, Location = new Point(16, 29), Text = "Агент" }; textBoxAgent.Font = Font; textBoxAgent.Location = new Point(16, 52); textBoxAgent.Size = new Size(288, 30); textBoxAgent.Text = "ProStar";
        var contractDateLabel = new Label { AutoSize = true, Font = Font, Location = new Point(16, 134), Text = "Дата завершення контракту" };
        dateTimePickerContract.Enabled = false; dateTimePickerContract.Font = Font; dateTimePickerContract.Format = DateTimePickerFormat.Short; dateTimePickerContract.Location = new Point(16, 157); dateTimePickerContract.Size = new Size(288, 30);
        buttonSavePlayerAgent = CreatePrimaryButton("Зберегти агента", buttonSavePlayerAgent_Click); buttonSavePlayerAgent.Location = new Point(16, 90); buttonSavePlayerAgent.Size = new Size(288, 32);
        buttonExtendContract = CreatePrimaryButton("Зберегти нову дату контракту", buttonExtendContract_Click); buttonExtendContract.Location = new Point(16, 198); buttonExtendContract.Size = new Size(288, 32);
        contract.Controls.AddRange(new Control[] { agentLabel, textBoxAgent, buttonSavePlayerAgent, contractDateLabel, dateTimePickerContract, buttonExtendContract });
        var hint = new Label { AutoSize = true, ForeColor = Color.FromArgb(83, 101, 122), Location = new Point(650, 540), Size = new Size(320, 45), Text = "Зміну дати дозволено, якщо до завершення\r\nлишився місяць або менше." };
        panelPlayerManagement.Controls.AddRange(new Control[] { selectLabel, comboBoxPlayerManagement, labelPlayerManagementName, labelPlayerManagementProfile, details, chart, valuation, contract, hint });
    }

    private void BuildTransferPage()
    {
        textBoxTransferSearch = FilterBox("Гравець або клуб"); comboBoxTransferSeason = FilterCombo("Усі сезони");
        textBoxTransferSearch.Location = new Point(4, 40); comboBoxTransferSeason.Location = new Point(298, 40); buttonAddTransfer.Location = new Point(760, 35); buttonAddTransfer.Size = new Size(210, 42);
        dataGridViewTransfers.Location = new Point(4, 94); dataGridViewTransfers.Size = new Size(966, 380); dataGridViewTransfers.Name = "dataGridViewTransfers";
        dataGridViewTransfers.Columns.Add("Date", "Дата"); dataGridViewTransfers.Columns.Add("Player", "Гравець"); dataGridViewTransfers.Columns.Add("From", "З клубу"); dataGridViewTransfers.Columns.Add("To", "До клубу"); dataGridViewTransfers.Columns.Add("Fee", "Сума");
        dataGridViewTransfers.Size = new Size(966, 416);
        panelTransfers.Controls.AddRange(new Control[] { textBoxTransferSearch, comboBoxTransferSeason, buttonAddTransfer, dataGridViewTransfers });
        AddPaging(panelTransfers, labelTransferPage, buttonTransferPrevious, buttonTransferNext, 575);
    }

    private void BuildMatchPage()
    {
        comboBoxCalendarMode = FilterCombo("Календар клубу"); comboBoxCalendarMode.Items.Add("Календар стадіону"); comboBoxCalendarMode.Items.Add("Календар змагання");
        comboBoxCalendarTarget = CreateSearchComboBox("Shakhtar Donetsk", "Dynamo Kyiv", "Olimpiyskiy", "Premier Liga");
        comboBoxCalendarMonth = FilterCombo("Листопад 2026"); comboBoxCalendarMonth.Items.Add("Грудень 2026");
        comboBoxCalendarMode.Location = new Point(4, 40); comboBoxCalendarTarget.Location = new Point(210, 40); comboBoxCalendarTarget.Size = new Size(220, 30); comboBoxCalendarMonth.Location = new Point(440, 40); buttonAddMatch.Location = new Point(760, 35); buttonAddMatch.Size = new Size(210, 42);
        labelCalendarTitle = new Label { AutoSize = true, Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold), Location = new Point(4, 99), Name = "labelCalendarTitle", Text = "Календар матчів" };
        calendarTable.ColumnCount = 7; calendarTable.RowCount = 7; calendarTable.BackColor = Color.FromArgb(220, 229, 240); calendarTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single; calendarTable.Location = new Point(4, 135); calendarTable.Name = "calendarTable"; calendarTable.Size = new Size(966, 430);
        for (var column = 0; column < 7; column++) calendarTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        calendarTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
        for (var row = 1; row < 7; row++) calendarTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        labelCalendarGame = new Label
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(83, 101, 122),
            Location = new Point(4, 580),
            Text = "Натисніть клітинку з матчем, щоб обрати його."
        };
        comboBoxCalendarGame = new ComboBox
        {
            DropDownHeight = 300,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Enabled = false,
            FormattingEnabled = true,
            IntegralHeight = false,
            Location = new Point(4, 606),
            MaxDropDownItems = 10,
            Size = new Size(700, 30)
        };
        comboBoxCalendarGame.SelectedIndexChanged += calendarGameSelection_Changed;
        buttonCancelGame = CreatePrimaryButton("Скасувати вибраний матч", buttonCancelGame_Click);
        buttonCancelGame.Enabled = false;
        buttonCancelGame.Location = new Point(760, 600);
        buttonCancelGame.Size = new Size(210, 42);
        panelMatches.Controls.AddRange(new Control[]
        {
            comboBoxCalendarMode,
            comboBoxCalendarTarget,
            comboBoxCalendarMonth,
            buttonAddMatch,
            labelCalendarTitle,
            calendarTable,
            labelCalendarGame,
            comboBoxCalendarGame,
            buttonCancelGame
        });
    }

    #endregion
}
