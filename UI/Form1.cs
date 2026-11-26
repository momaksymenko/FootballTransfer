using Services.Dtos;
using Services.Dtos.Requests;
using Services.Implementations;
using UI.Forms;

namespace UI;

public partial class Form1 : Form
{
    private const int ListPageSize = 20;
    private const int SquadPageSize = 5;

    private readonly CompetitionService? _competitionService;
    private readonly ClubService? _clubService;
    private readonly PlayerService? _playerService;
    private readonly TransferService? _transferService;
    private readonly GameService? _gameService;
    private readonly LookupService? _lookupService;
    private readonly Dictionary<DataGridView, int> _currentPages = new();
    private readonly Dictionary<DataGridView, int> _totalPages = new();
    private readonly ToolTip _calendarToolTip = new();
    private bool _isLoading;
    private int _calendarLoadVersion;

    public Form1(
        CompetitionService? competitionService,
        ClubService? clubService,
        PlayerService? playerService,
        TransferService? transferService,
        GameService? gameService,
        LookupService? lookupService)
    {
        _competitionService = competitionService;
        _clubService = clubService;
        _playerService = playerService;
        _transferService = transferService;
        _gameService = gameService;
        _lookupService = lookupService;

        InitializeComponent();
        EnableGridSorting();
        InitializePaging();
        ConfigureEvents();
        Load += Form1_Load;
        ShowPage(panelCompetitions, buttonNavCompetitions, "Змагання");
    }

    private async void Form1_Load(object? sender, EventArgs e)
    {
        if (!CanLoadData())
        {
            return;
        }

        _isLoading = true;

        try
        {
            await LoadLookupsAsync();
            await ReloadAllAsync();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "Не вдалося завантажити дані з бази даних.\r\n" + exception.Message,
                "FootballTransfer",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private void ConfigureEvents()
    {
        textBoxCompetitionSearch.TextChanged += competitionFilter_Changed;
        comboBoxCompetitionCountry.SelectedIndexChanged += competitionFilter_Changed;
        textBoxClubSearch.TextChanged += clubFilter_Changed;
        comboBoxClubCompetition.SelectedIndexChanged += clubFilter_Changed;
        comboBoxClubStadiumFilter.SelectedIndexChanged += clubFilter_Changed;
        textBoxPlayerSearch.TextChanged += playerFilter_Changed;
        comboBoxPlayerClubFilter.SelectedIndexChanged += playerFilter_Changed;
        comboBoxPlayerPositionFilter.SelectedIndexChanged += playerFilter_Changed;
        textBoxTransferSearch.TextChanged += transferFilter_Changed;
        comboBoxTransferSeason.SelectedIndexChanged += transferFilter_Changed;
        comboBoxClubManagement.SelectedIndexChanged += clubManagement_Changed;
        comboBoxPlayerManagement.SelectedIndexChanged += playerManagement_Changed;
        comboBoxCalendarMode.SelectedIndexChanged += calendarFilter_Changed;
        comboBoxCalendarTarget.SelectedIndexChanged += calendarFilter_Changed;
        comboBoxCalendarMonth.SelectedIndexChanged += calendarFilter_Changed;
    }

    private async Task LoadLookupsAsync()
    {
        if (_lookupService is null || _transferService is null || _gameService is null)
        {
            return;
        }

        var countries = await _lookupService.GetCountryOptionsAsync();
        var competitions = await _lookupService.GetCompetitionOptionsAsync();
        var stadiums = await _lookupService.GetStadiumOptionsAsync();
        var clubs = await _lookupService.GetClubOptionsAsync();
        var players = await _lookupService.GetPlayerOptionsAsync();
        var freePlayers = await _lookupService.GetFreePlayerOptionsAsync();
        var positions = await _lookupService.GetPositionOptionsAsync();
        var seasons = await _transferService.GetSeasonsAsync();
        var months = await _gameService.GetAvailableMonthsAsync();

        BindOptions(comboBoxCompetitionCountry, countries, "Усі країни");
        BindOptions(comboBoxClubCompetition, competitions, "Усі змагання");
        BindOptions(comboBoxClubStadiumFilter, stadiums, "Усі стадіони");
        BindOptions(comboBoxPlayerClubFilter, clubs, "Усі клуби");
        BindOptions(comboBoxPlayerPositionFilter, positions, "Усі позиції");
        BindOptions(comboBoxClubManagement, clubs, null);
        BindOptions(comboBoxPlayerManagement, players, null);
        BindOptions(comboBoxStadium, stadiums, null);
        BindFreePlayerOptions(freePlayers);
        BindOptions(comboBoxAssignedPlayerPosition, positions, null);
        BindOptions(comboBoxTransferSeason, seasons.Select(CreateOption).ToList(), "Усі сезони");
        BindOptions(comboBoxCalendarMonth, months.Select(CreateMonthOption).ToList(), null);

        comboBoxCalendarMode.Items.Clear();
        comboBoxCalendarMode.Items.AddRange(["Календар клубу", "Календар стадіону", "Календар змагання"]);
        comboBoxCalendarMode.SelectedIndex = 0;
        BindOptions(comboBoxCalendarTarget, clubs, null);
    }

    private async Task ReloadAllAsync()
    {
        await ReloadCompetitionsAsync();
        await ReloadClubsAsync();
        await ReloadPlayersAsync();
        await ReloadTransfersAsync();
        await ReloadClubManagementAsync();
        await ReloadPlayerManagementAsync();
        await ReloadCalendarAsync();
    }

    private async Task ReloadCompetitionsAsync()
    {
        if (_competitionService is null)
        {
            return;
        }

        var result = await _competitionService.GetPageAsync(
            textBoxCompetitionSearch.Text,
            GetValue(comboBoxCompetitionCountry),
            _currentPages[dataGridViewCompetitions],
            ListPageSize);

        dataGridViewCompetitions.Rows.Clear();

        foreach (var item in result.Items)
        {
            var row = dataGridViewCompetitions.Rows.Add(
                item.CompetitionCode ?? item.CompetitionId,
                item.Name,
                item.CountryName ?? "Міжнародне",
                item.ClubCount);
            dataGridViewCompetitions.Rows[row].Tag = item.CompetitionId;
        }

        SetPaging(dataGridViewCompetitions, result.TotalCount, result.PageSize);
    }

    private async Task ReloadClubsAsync()
    {
        if (_clubService is null)
        {
            return;
        }

        var result = await _clubService.GetPageAsync(
            textBoxClubSearch.Text,
            GetValue(comboBoxClubCompetition),
            GetValue(comboBoxClubStadiumFilter),
            _currentPages[dataGridViewClubs],
            ListPageSize);

        dataGridViewClubs.Rows.Clear();

        foreach (var item in result.Items)
        {
            var row = dataGridViewClubs.Rows.Add(
                item.Name,
                item.CompetitionName ?? "—",
                item.StadiumName ?? "—",
                item.CoachName ?? "—");
            dataGridViewClubs.Rows[row].Tag = item.ClubId;
        }

        SetPaging(dataGridViewClubs, result.TotalCount, result.PageSize);
    }

    private async Task ReloadPlayersAsync()
    {
        if (_playerService is null)
        {
            return;
        }

        var result = await _playerService.GetPageAsync(
            textBoxPlayerSearch.Text,
            GetIntValue(comboBoxPlayerClubFilter),
            GetValue(comboBoxPlayerPositionFilter),
            _currentPages[dataGridViewPlayers],
            ListPageSize);

        dataGridViewPlayers.Rows.Clear();

        foreach (var item in result.Items)
        {
            var row = dataGridViewPlayers.Rows.Add(
                item.FullName,
                item.ClubName ?? "Без клубу",
                item.PositionName ?? "—",
                FormatDate(item.ContractExpirationDate));
            dataGridViewPlayers.Rows[row].Tag = item.PlayerId;
        }

        SetPaging(dataGridViewPlayers, result.TotalCount, result.PageSize);
    }

    private async Task ReloadTransfersAsync()
    {
        if (_transferService is null)
        {
            return;
        }

        var result = await _transferService.GetPageAsync(
            textBoxTransferSearch.Text,
            GetValue(comboBoxTransferSeason),
            _currentPages[dataGridViewTransfers],
            ListPageSize);

        dataGridViewTransfers.Rows.Clear();

        foreach (var item in result.Items)
        {
            var row = dataGridViewTransfers.Rows.Add(
                item.TransferDate.ToString("dd.MM.yyyy"),
                item.PlayerName,
                item.FromClubName,
                item.ToClubName,
                FormatMoney(item.TransferFee));
            dataGridViewTransfers.Rows[row].Tag = item.TransferId;
        }

        SetPaging(dataGridViewTransfers, result.TotalCount, result.PageSize);
    }

    private async Task ReloadClubManagementAsync()
    {
        if (_clubService is null || !GetIntValue(comboBoxClubManagement).HasValue)
        {
            return;
        }

        var club = await _clubService.GetManagementAsync(GetIntValue(comboBoxClubManagement)!.Value);

        if (club is null)
        {
            return;
        }

        textBoxCoach.Text = club.CoachName ?? string.Empty;
        SelectOption(comboBoxStadium, club.StadiumName);
        labelClubManagementInfo.Text = string.IsNullOrWhiteSpace(club.CompetitionName)
            ? club.Name
            : $"{club.Name}  •  {club.CompetitionName}";
        labelPositionCounts.Text = string.Join(
            Environment.NewLine,
            club.PositionCounts
                .Select(item => $"{item.PositionName}: {item.PlayerCount}")
                .Chunk(2)
                .Select(items => string.Join("     ", items)));
        dataGridViewClubSquad.Rows.Clear();

        foreach (var item in club.Squad.Skip((_currentPages[dataGridViewClubSquad] - 1) * SquadPageSize).Take(SquadPageSize))
        {
            var row = dataGridViewClubSquad.Rows.Add(item.FullName, item.PositionName ?? "—", FormatDate(item.ContractExpirationDate));
            dataGridViewClubSquad.Rows[row].Tag = item.PlayerId;
        }

        SetPaging(dataGridViewClubSquad, club.Squad.Count, SquadPageSize);
    }

    private async Task ReloadPlayerManagementAsync()
    {
        if (_playerService is null || !GetIntValue(comboBoxPlayerManagement).HasValue)
        {
            return;
        }

        var player = await _playerService.GetManagementAsync(GetIntValue(comboBoxPlayerManagement)!.Value);

        if (player is null)
        {
            return;
        }

        textBoxAgent.Text = player.AgentName ?? string.Empty;
        labelPlayerManagementName.Text = player.FullName;
        labelPlayerManagementProfile.Text = string.Join(
            "  •  ",
            new[]
            {
                player.PositionName,
                player.ClubName ?? "Без клубу",
                player.HeightInCm.HasValue ? $"{player.HeightInCm} см" : null
            }.Where(value => !string.IsNullOrWhiteSpace(value)));
        labelPlayerDetails.Text = $"Дата народження: {FormatDate(player.DateOfBirth)}\r\n" +
                                  $"Робоча нога: {player.Foot ?? "—"}\r\n" +
                                  $"Підпозиція: {player.SubPosition ?? "—"}";

        if (player.ContractExpirationDate.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var canChangeContractDate = player.ContractExpirationDate.Value <= today.AddMonths(1);

            dateTimePickerContract.Visible = true;
            dateTimePickerContract.Enabled = canChangeContractDate;
            dateTimePickerContract.Format = DateTimePickerFormat.Short;
            dateTimePickerContract.Value = player.ContractExpirationDate.Value.ToDateTime(TimeOnly.MinValue);
            buttonExtendContract.Location = new Point(16, 198);
            buttonExtendContract.Enabled = canChangeContractDate;
            buttonExtendContract.Text = canChangeContractDate
                ? "Зберегти нову дату контракту"
                : "Зміна дати недоступна";
        }
        else
        {
            dateTimePickerContract.Visible = false;
            dateTimePickerContract.Enabled = true;
            buttonExtendContract.Location = new Point(16, 157);
            buttonExtendContract.Enabled = true;
            buttonExtendContract.Text = "Обрати дату контракту";
        }

        DrawValuationChart(player.ValuationHistory);
    }

    private async Task ReloadCalendarAsync()
    {
        var loadVersion = ++_calendarLoadVersion;
        ClearCalendarGameSelection();

        if (_gameService is null || !DateOnly.TryParse(GetValue(comboBoxCalendarMonth), out var month))
        {
            return;
        }

        var mode = comboBoxCalendarMode.Text;
        var value = GetValue(comboBoxCalendarTarget);
        var games = await _gameService.GetCalendarAsync(
            month,
            mode == "Календар клубу" ? ParseInt(value) : null,
            mode == "Календар стадіону" ? value : null,
            mode == "Календар змагання" ? value : null);

        if (loadVersion != _calendarLoadVersion)
        {
            return;
        }

        labelCalendarTitle.Text = $"{month.ToString("MMMM yyyy", new System.Globalization.CultureInfo("uk-UA"))} • {comboBoxCalendarTarget.Text}";
        CreateCalendar(month, games);
    }

    private void CreateCalendar(DateOnly month, List<GameCalendarItemDto> games)
    {
        calendarTable.SuspendLayout();

        try
        {
            calendarTable.Controls.Clear();
            string[] weekDays = ["Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд"];

            for (var column = 0; column < weekDays.Length; column++)
            {
                calendarTable.Controls.Add(new Label
                {
                    AutoSize = false,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(72, 92, 117),
                    Text = weekDays[column],
                    TextAlign = ContentAlignment.MiddleCenter
                }, column, 0);
            }

            var offset = ((int)month.DayOfWeek + 6) % 7;
            var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);

            for (var day = 1; day <= daysInMonth; day++)
            {
                var date = new DateOnly(month.Year, month.Month, day);
                var gamesForDate = games.Where(item => item.GameDate == date).ToList();
                var cell = new Label
                {
                    AutoSize = false,
                    BackColor = gamesForDate.Count == 0 ? Color.White : Color.FromArgb(224, 237, 251),
                    BorderStyle = BorderStyle.FixedSingle,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 8.5F),
                    Padding = new Padding(4),
                    TextAlign = ContentAlignment.TopLeft
                };

                if (gamesForDate.Count == 0)
                {
                    cell.Text = day.ToString();
                }
                else
                {
                    cell.Text = $"{day}\r\n{CreateCalendarCellText(gamesForDate)}";
                    cell.Cursor = Cursors.Hand;
                    cell.Tag = gamesForDate;
                    cell.Click += calendarCell_Click;
                    _calendarToolTip.SetToolTip(cell, CreateCalendarToolTip(gamesForDate));
                }

                var index = offset + day - 1;
                calendarTable.Controls.Add(cell, index % 7, index / 7 + 1);
            }
        }
        finally
        {
            calendarTable.ResumeLayout(true);
        }
    }

    private void calendarCell_Click(object? sender, EventArgs e)
    {
        if (sender is not Label cell || cell.Tag is not List<GameCalendarItemDto> games)
        {
            return;
        }

        var options = games
            .Select(game => new SelectOptionDto
            {
                Value = game.GameId.ToString(),
                Text = $"{game.HomeClubName} — {game.AwayClubName} · {game.CompetitionName}"
            })
            .ToList();

        comboBoxCalendarGame.DataSource = null;
        comboBoxCalendarGame.DisplayMember = nameof(SelectOptionDto.Text);
        comboBoxCalendarGame.ValueMember = nameof(SelectOptionDto.Value);
        comboBoxCalendarGame.DataSource = options;
        comboBoxCalendarGame.Enabled = true;
        comboBoxCalendarGame.SelectedIndex = 0;
        buttonCancelGame.Enabled = true;
    }

    private void calendarGameSelection_Changed(object? sender, EventArgs e)
    {
        if (comboBoxCalendarGame.SelectedItem is not SelectOptionDto option)
        {
            return;
        }

        labelCalendarGame.Text = "Вибраний матч: " + option.Text;
        buttonCancelGame.Enabled = true;
    }

    private void ClearCalendarGameSelection()
    {
        comboBoxCalendarGame.DataSource = null;
        comboBoxCalendarGame.Items.Clear();
        comboBoxCalendarGame.Enabled = false;
        buttonCancelGame.Enabled = false;
        labelCalendarGame.Text = "Натисніть клітинку з матчем, щоб обрати його.";
    }

    private async void competitionFilter_Changed(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        ResetPage(dataGridViewCompetitions);
        await ReloadCompetitionsAsync();
    }

    private async void clubFilter_Changed(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        ResetPage(dataGridViewClubs);
        await ReloadClubsAsync();
    }

    private async void playerFilter_Changed(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        ResetPage(dataGridViewPlayers);
        await ReloadPlayersAsync();
    }

    private async void transferFilter_Changed(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        ResetPage(dataGridViewTransfers);
        await ReloadTransfersAsync();
    }

    private async void clubManagement_Changed(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        ResetPage(dataGridViewClubSquad);
        await ReloadClubManagementAsync();
    }

    private async void playerManagement_Changed(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        await ReloadPlayerManagementAsync();
    }

    private async void calendarFilter_Changed(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        await UpdateCalendarTargetAsync();
        await ReloadCalendarAsync();
    }

    private async Task UpdateCalendarTargetAsync()
    {
        if (_lookupService is null) return;
        var selected = GetValue(comboBoxCalendarTarget);
        List<SelectOptionDto> options;

        if (comboBoxCalendarMode.Text == "Календар стадіону")
        {
            options = await _lookupService.GetStadiumOptionsAsync();
        }
        else if (comboBoxCalendarMode.Text == "Календар змагання")
        {
            options = await _lookupService.GetCompetitionOptionsAsync();
        }
        else
        {
            options = await _lookupService.GetClubOptionsAsync();
        }

        _isLoading = true;
        BindOptions(comboBoxCalendarTarget, options, null);
        SelectOption(comboBoxCalendarTarget, selected);
        _isLoading = false;
    }

    private async void dataGridViewCompetitions_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dataGridViewCompetitions.Rows[e.RowIndex].Tag is not string competitionId) return;
        using var form = new CompetitionDetailsForm(
            _competitionService,
            _lookupService,
            competitionId);
        form.ShowDialog(this);

        await ReloadCompetitionsAsync();
        await ReloadClubsAsync();
    }

    private async void buttonPreviousPage_Click(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: DataGridView grid } || _currentPages[grid] <= 1) return;
        _currentPages[grid]--;
        await ReloadGridAsync(grid);
    }

    private async void buttonNextPage_Click(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: DataGridView grid } || _currentPages[grid] >= _totalPages[grid]) return;
        _currentPages[grid]++;
        await ReloadGridAsync(grid);
    }

    private async Task ReloadGridAsync(DataGridView grid)
    {
        if (grid == dataGridViewCompetitions) await ReloadCompetitionsAsync();
        else if (grid == dataGridViewClubs) await ReloadClubsAsync();
        else if (grid == dataGridViewPlayers) await ReloadPlayersAsync();
        else if (grid == dataGridViewTransfers) await ReloadTransfersAsync();
        else await ReloadClubManagementAsync();
    }

    private void InitializePaging()
    {
        RegisterPaging(dataGridViewCompetitions, labelCompetitionPage, buttonCompetitionPrevious, buttonCompetitionNext);
        RegisterPaging(dataGridViewClubs, labelClubPage, buttonClubPrevious, buttonClubNext);
        RegisterPaging(dataGridViewPlayers, labelPlayerPage, buttonPlayerPrevious, buttonPlayerNext);
        RegisterPaging(dataGridViewTransfers, labelTransferPage, buttonTransferPrevious, buttonTransferNext);
        RegisterPaging(dataGridViewClubSquad, labelClubSquadPage, buttonClubSquadPrevious, buttonClubSquadNext);
    }

    private void EnableGridSorting()
    {
        var grids = new[]
        {
            dataGridViewCompetitions,
            dataGridViewClubs,
            dataGridViewPlayers,
            dataGridViewTransfers,
            dataGridViewClubSquad
        };

        foreach (var grid in grids)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }
    }

    private void RegisterPaging(DataGridView grid, Label label, Button previous, Button next)
    {
        _currentPages.Add(grid, 1);
        _totalPages.Add(grid, 1);
        previous.Tag = grid;
        next.Tag = grid;
        label.Text = "Сторінка 1 з 1";
    }

    private void SetPaging(DataGridView grid, int count, int pageSize)
    {
        var pages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        _totalPages[grid] = pages;
        GetPageLabel(grid).Text = $"Сторінка {_currentPages[grid]} з {pages}";
    }

    private Label GetPageLabel(DataGridView grid)
    {
        if (grid == dataGridViewCompetitions) return labelCompetitionPage;
        if (grid == dataGridViewClubs) return labelClubPage;
        if (grid == dataGridViewPlayers) return labelPlayerPage;
        if (grid == dataGridViewTransfers) return labelTransferPage;
        return labelClubSquadPage;
    }

    private static void BindOptions(ComboBox comboBox, List<SelectOptionDto> options, string? emptyText)
    {
        var items = new List<SelectOptionDto>();
        if (!string.IsNullOrWhiteSpace(emptyText)) items.Add(new SelectOptionDto { Value = string.Empty, Text = emptyText });
        items.AddRange(options);
        comboBox.DataSource = null;
        comboBox.DropDownHeight = 300;
        comboBox.DisplayMember = nameof(SelectOptionDto.Text);
        comboBox.ValueMember = nameof(SelectOptionDto.Value);
        comboBox.IntegralHeight = false;
        comboBox.MaxDropDownItems = 10;
        comboBox.DataSource = items;
    }

    private void BindFreePlayerOptions(List<SelectOptionDto> freePlayers)
    {
        comboBoxFreePlayer.Enabled = freePlayers.Count > 0;
        buttonAssignPlayer.Enabled = freePlayers.Count > 0;

        if (freePlayers.Count > 0)
        {
            BindOptions(comboBoxFreePlayer, freePlayers, null);
            return;
        }

        comboBoxFreePlayer.DataSource = null;
        comboBoxFreePlayer.Items.Clear();
        comboBoxFreePlayer.Items.Add("Немає вільних гравців");
        comboBoxFreePlayer.SelectedIndex = 0;
    }

    private static SelectOptionDto CreateOption(string value)
    {
        return new SelectOptionDto { Value = value, Text = value };
    }

    private static SelectOptionDto CreateMonthOption(DateOnly month)
    {
        return new SelectOptionDto
        {
            Value = month.ToString("yyyy-MM-dd"),
            Text = month.ToString("MMMM yyyy", new System.Globalization.CultureInfo("uk-UA"))
        };
    }

    private static string? GetValue(ComboBox comboBox)
    {
        return comboBox.SelectedItem is SelectOptionDto option && !string.IsNullOrWhiteSpace(option.Value) ? option.Value : null;
    }

    private static int? GetIntValue(ComboBox comboBox)
    {
        return ParseInt(GetValue(comboBox));
    }

    private static int? ParseInt(string? value)
    {
        return int.TryParse(value, out var result) ? result : null;
    }

    private static void SelectOption(ComboBox comboBox, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;

        for (var index = 0; index < comboBox.Items.Count; index++)
        {
            if (comboBox.Items[index] is SelectOptionDto option && option.Value == value)
            {
                comboBox.SelectedIndex = index;
                return;
            }
        }
    }

    private void ResetPage(DataGridView grid)
    {
        _currentPages[grid] = 1;
    }

    private static string FormatDate(DateOnly? date)
    {
        return date?.ToString("dd.MM.yyyy") ?? "—";
    }

    private static string FormatMoney(decimal? value)
    {
        return value.HasValue ? $"€{value.Value:N0}" : "—";
    }

    private bool CanLoadData()
    {
        return _competitionService is not null && _clubService is not null && _playerService is not null &&
               _transferService is not null && _gameService is not null &&
               _lookupService is not null;
    }

    private void buttonNavCompetitions_Click(object? sender, EventArgs e)
    {
        ShowPage(panelCompetitions, buttonNavCompetitions, "Змагання");
    }

    private void buttonNavClubs_Click(object? sender, EventArgs e)
    {
        ShowPage(panelClubs, buttonNavClubs, "Клуби");
    }

    private void buttonNavClubManagement_Click(object? sender, EventArgs e)
    {
        ShowPage(panelClubManagement, buttonNavClubManagement, "Управління клубами");
    }

    private void buttonNavPlayers_Click(object? sender, EventArgs e)
    {
        ShowPage(panelPlayers, buttonNavPlayers, "Гравці");
    }

    private void buttonNavPlayerManagement_Click(object? sender, EventArgs e)
    {
        ShowPage(panelPlayerManagement, buttonNavPlayerManagement, "Управління гравцями");
    }

    private void buttonNavTransfers_Click(object? sender, EventArgs e)
    {
        ShowPage(panelTransfers, buttonNavTransfers, "Трансфери");
    }

    private void buttonNavMatches_Click(object? sender, EventArgs e)
    {
        ShowPage(panelMatches, buttonNavMatches, "Матчі та календар");
    }

    private async void buttonAddCompetition_Click(object? sender, EventArgs e)
    {
        var created = OpenEditor(
            "Додати змагання",
            values => _competitionService!.CreateAsync(new CreateCompetitionRequestDto
            {
                CompetitionId = GetTextValue(values, "Код змагання"),
                Name = GetTextValue(values, "Назва"),
                CountryName = GetTextValue(values, "Країна"),
                Type = GetTextValue(values, "Тип")
            }),
            "Код змагання", "Назва", "Країна", "Тип");

        if (created)
        {
            await RefreshAfterWriteAsync();
        }
    }

    private async void buttonAddClub_Click(object? sender, EventArgs e)
    {
        var created = OpenEditor(
            "Додати клуб",
            values => _clubService!.CreateAsync(new CreateClubRequestDto
            {
                ClubCode = GetTextValue(values, "Код клубу"),
                Name = GetTextValue(values, "Назва"),
                StadiumName = GetTextValue(values, "Стадіон"),
                CoachName = GetTextValue(values, "Тренер")
            }),
            "Код клубу", "Назва", "Стадіон", "Тренер");

        if (created)
        {
            await RefreshAfterWriteAsync();
        }
    }

    private async void buttonAddPlayer_Click(object? sender, EventArgs e)
    {
        var created = OpenEditor(
            "Додати гравця",
            values => _playerService!.CreateAsync(new CreatePlayerRequestDto
            {
                FirstName = GetTextValue(values, "Ім’я"),
                LastName = GetTextValue(values, "Прізвище"),
                CurrentClubId = GetIntTextValue(values, "Поточний клуб"),
                PositionName = GetTextValue(values, "Позиція")
            }),
            "Ім’я", "Прізвище", "Поточний клуб", "Позиція");

        if (created)
        {
            await RefreshAfterWriteAsync();
        }
    }

    private async void buttonAddTransfer_Click(object? sender, EventArgs e)
    {
        var created = OpenEditor(
            "Додати трансфер",
            values => CreateTransferAsync(values),
            "Гравець", "Клуб відправлення", "Клуб призначення", "Дата трансферу",
            "Дата завершення нового контракту", "Сума трансферу");

        if (created)
        {
            await RefreshAfterWriteAsync();
        }
    }

    private async void buttonAddMatch_Click(object? sender, EventArgs e)
    {
        var created = OpenEditor(
            "Додати матч",
            values => _gameService!.CreateAsync(new CreateGameRequestDto
            {
                CompetitionId = GetTextValue(values, "Змагання"),
                GameDate = GetDateValue(values, "Дата"),
                HomeClubId = GetIntTextValue(values, "Домашній клуб") ?? 0,
                AwayClubId = GetIntTextValue(values, "Гостьовий клуб") ?? 0,
                StadiumName = GetTextValue(values, "Стадіон")
            }),
            "Змагання", "Дата", "Домашній клуб", "Гостьовий клуб", "Стадіон");

        if (created)
        {
            await RefreshAfterWriteAsync();
        }
    }

    private async void buttonAddValuation_Click(object? sender, EventArgs e)
    {
        var playerId = GetIntValue(comboBoxPlayerManagement);

        if (!playerId.HasValue)
        {
            MessageBox.Show("Спочатку оберіть гравця.", "FootballTransfer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var created = OpenEditor(
            "Додати ринкову оцінку",
            values => CreateValuationAsync(playerId.Value, values),
            "Дата оцінки", "Змагання (необов’язково)", "Ринкова вартість");

        if (created)
        {
            await RefreshAfterWriteAsync();
        }
    }

    private async void buttonSavePlayerAgent_Click(object? sender, EventArgs e)
    {
        var playerId = GetIntValue(comboBoxPlayerManagement);

        if (!playerId.HasValue || _playerService is null)
        {
            return;
        }

        var result = await _playerService.UpdateAgentAsync(new UpdatePlayerAgentRequestDto
        {
            PlayerId = playerId.Value,
            AgentName = textBoxAgent.Text
        });

        await HandlePlayerManagementResultAsync(result);
    }

    private async void buttonExtendContract_Click(object? sender, EventArgs e)
    {
        var playerId = GetIntValue(comboBoxPlayerManagement);

        if (!playerId.HasValue || _playerService is null)
        {
            return;
        }

        if (!dateTimePickerContract.Visible)
        {
            dateTimePickerContract.Visible = true;
            dateTimePickerContract.Enabled = true;
            dateTimePickerContract.Format = DateTimePickerFormat.Short;
            buttonExtendContract.Location = new Point(16, 198);
            buttonExtendContract.Text = "Зберегти обрану дату";
            return;
        }

        ServiceResultDto result;

        if (dateTimePickerContract.Enabled)
        {
            result = await _playerService.UpdateContractExpirationDateAsync(
                new UpdatePlayerContractExpirationDateRequestDto
                {
                    PlayerId = playerId.Value,
                    ContractExpirationDate = DateOnly.FromDateTime(dateTimePickerContract.Value.Date)
                });
        }
        else
        {
            return;
        }

        await HandlePlayerManagementResultAsync(result);
    }

    private bool OpenEditor(
        string title,
        Func<IReadOnlyDictionary<string, object?>, Task<ServiceResultDto>> saveHandler,
        params string[] fields)
    {
        using var form = new EditPreviewForm(_lookupService, saveHandler, title, fields);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    private async Task<ServiceResultDto> CreateTransferAsync(IReadOnlyDictionary<string, object?> values)
    {
        if (!TryGetDecimalValue(values, "Сума трансферу", out var transferFee))
        {
            return CreateFailure("Сума трансферу", "Вкажіть коректну суму або залиште поле порожнім.");
        }

        return await _transferService!.CreateAsync(new CreateTransferRequestDto
        {
            PlayerId = GetIntTextValue(values, "Гравець") ?? 0,
            TransferDate = GetDateValue(values, "Дата трансферу"),
            ContractExpirationDate = GetDateValue(values, "Дата завершення нового контракту"),
            FromClubId = GetIntTextValue(values, "Клуб відправлення") ?? 0,
            ToClubId = GetIntTextValue(values, "Клуб призначення") ?? 0,
            TransferFee = transferFee
        });
    }

    private async Task<ServiceResultDto> CreateValuationAsync(
        int playerId,
        IReadOnlyDictionary<string, object?> values)
    {
        if (!TryGetDecimalValue(values, "Ринкова вартість", out var marketValue) || !marketValue.HasValue)
        {
            return CreateFailure("Ринкова вартість", "Вкажіть коректну ринкову вартість.");
        }

        return await _playerService!.AddValuationAsync(new CreatePlayerValuationRequestDto
        {
            PlayerId = playerId,
            ValuationDate = GetDateValue(values, "Дата оцінки"),
            CompetitionId = GetTextValue(values, "Змагання (необов’язково)"),
            MarketValueInEur = marketValue.Value
        });
    }

    private async void buttonSaveClubSettings_Click(object? sender, EventArgs e)
    {
        var clubId = GetIntValue(comboBoxClubManagement);

        if (!clubId.HasValue || _clubService is null)
        {
            return;
        }

        var result = await _clubService.UpdateSettingsAsync(new UpdateClubSettingsRequestDto
        {
            ClubId = clubId.Value,
            CoachName = textBoxCoach.Text,
            StadiumName = GetValue(comboBoxStadium)
        });

        await HandleClubManagementResultAsync(result);
    }

    private async void buttonAssignPlayer_Click(object? sender, EventArgs e)
    {
        var clubId = GetIntValue(comboBoxClubManagement);
        var playerId = GetIntValue(comboBoxFreePlayer);
        var positionName = GetValue(comboBoxAssignedPlayerPosition);

        if (!clubId.HasValue || !playerId.HasValue || _clubService is null)
        {
            MessageBox.Show("Оберіть клуб, вільного гравця та позицію.", "FootballTransfer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = await _clubService.AssignPlayerAsync(new AssignPlayerToClubRequestDto
        {
            ClubId = clubId.Value,
            PlayerId = playerId.Value,
            PositionName = positionName ?? string.Empty
        });

        await HandleClubManagementResultAsync(result);
    }

    private async void buttonReleasePlayer_Click(object? sender, EventArgs e)
    {
        var clubId = GetIntValue(comboBoxClubManagement);
        var playerId = dataGridViewClubSquad.CurrentRow?.Tag is int selectedPlayerId
            ? selectedPlayerId
            : (int?)null;

        if (!clubId.HasValue || !playerId.HasValue || _clubService is null)
        {
            MessageBox.Show("Оберіть одного гравця у складі.", "FootballTransfer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(
            "Звільнити вибраного гравця зі складу? Він стане вільним агентом.",
            "Підтвердження звільнення",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        var result = await _clubService.ReleasePlayerAsync(new ReleasePlayerFromClubRequestDto
        {
            ClubId = clubId.Value,
            PlayerId = playerId.Value
        });

        await HandleClubManagementResultAsync(result);
    }

    private async void buttonCancelGame_Click(object? sender, EventArgs e)
    {
        var gameId = GetIntValue(comboBoxCalendarGame);

        if (!gameId.HasValue || _gameService is null ||
            comboBoxCalendarGame.SelectedItem is not SelectOptionDto selectedGame)
        {
            MessageBox.Show("Спочатку оберіть матч у календарі.", "FootballTransfer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(
            "Скасувати матч «" + selectedGame.Text + "»? Запис буде видалено з календаря.",
            "Підтвердження скасування",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        var result = await _gameService.CancelAsync(gameId.Value);

        if (!result.IsSuccess)
        {
            MessageBox.Show(
                string.Join(Environment.NewLine, result.Errors.Select(error => error.Message)),
                "Перевірка даних",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        await ReloadCalendarAsync();
    }

    private async void dataGridViewClubSquad_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dataGridViewClubSquad.Rows[e.RowIndex].Tag is not int playerId || _clubService is null)
        {
            return;
        }

        var changed = OpenEditor(
            "Змінити позицію гравця",
            values => _clubService.ChangePlayerPositionAsync(new ChangePlayerPositionRequestDto
            {
                PlayerId = playerId,
                PositionName = GetTextValue(values, "Позиція")
            }),
            "Позиція");

        if (changed)
        {
            await RefreshAfterWriteAsync();
        }
    }

    private async Task HandleClubManagementResultAsync(ServiceResultDto result)
    {
        if (!result.IsSuccess)
        {
            MessageBox.Show(
                string.Join(Environment.NewLine, result.Errors.Select(error => error.Message)),
                "Перевірка даних",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        await RefreshAfterWriteAsync();
    }

    private async Task HandlePlayerManagementResultAsync(ServiceResultDto result)
    {
        if (!result.IsSuccess)
        {
            MessageBox.Show(
                string.Join(Environment.NewLine, result.Errors.Select(error => error.Message)),
                "Перевірка даних",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        await RefreshAfterWriteAsync();
    }

    private void DrawValuationChart(IReadOnlyList<PlayerValuationHistoryItemDto> valuations)
    {
        formsPlotValuations.Plot.Clear();

        if (valuations.Count == 0)
        {
            formsPlotValuations.Plot.Title("Історія оцінок відсутня");
            formsPlotValuations.Refresh();
            return;
        }

        var dates = valuations.Select(valuation => valuation.ValuationDate.ToDateTime(TimeOnly.MinValue).ToOADate()).ToArray();
        var valuesInMillions = valuations.Select(valuation => (double)(valuation.MarketValueInEur / 1_000_000m)).ToArray();

        formsPlotValuations.Plot.AddScatter(dates, valuesInMillions);
        formsPlotValuations.Plot.XAxis.DateTimeFormat(true);
        formsPlotValuations.Plot.Title("Ринкова вартість");
        formsPlotValuations.Plot.YLabel("млн €");
        formsPlotValuations.Plot.XLabel("Дата оцінки");
        formsPlotValuations.Refresh();
    }

    private static string CreateCalendarCellText(IReadOnlyList<GameCalendarItemDto> games)
    {
        var firstGame = games[0];
        var firstTitle = $"{firstGame.HomeClubName} — {firstGame.AwayClubName}";

        return games.Count == 1 ? firstTitle : $"{firstTitle}\r\n+ ще {games.Count - 1}";
    }

    private static string CreateCalendarToolTip(IReadOnlyList<GameCalendarItemDto> games)
    {
        return string.Join(
            Environment.NewLine + Environment.NewLine,
            games.Select(game =>
                $"{game.GameDate:dd.MM.yyyy}\r\n{game.HomeClubName} — {game.AwayClubName}\r\n{game.CompetitionName}\r\n{game.StadiumName ?? "Стадіон не вказано"}"));
    }

    private async Task RefreshAfterWriteAsync()
    {
        var selectedCompetitionCountry = GetValue(comboBoxCompetitionCountry);
        var selectedClubCompetition = GetValue(comboBoxClubCompetition);
        var selectedClubStadium = GetValue(comboBoxClubStadiumFilter);
        var selectedPlayerClub = GetValue(comboBoxPlayerClubFilter);
        var selectedPlayerPosition = GetValue(comboBoxPlayerPositionFilter);
        var selectedClubId = GetValue(comboBoxClubManagement);
        var selectedPlayerId = GetValue(comboBoxPlayerManagement);
        var selectedTransferSeason = GetValue(comboBoxTransferSeason);

        _isLoading = true;

        try
        {
            await LoadLookupsAsync();
            SelectOption(comboBoxCompetitionCountry, selectedCompetitionCountry);
            SelectOption(comboBoxClubCompetition, selectedClubCompetition);
            SelectOption(comboBoxClubStadiumFilter, selectedClubStadium);
            SelectOption(comboBoxPlayerClubFilter, selectedPlayerClub);
            SelectOption(comboBoxPlayerPositionFilter, selectedPlayerPosition);
            SelectOption(comboBoxClubManagement, selectedClubId);
            SelectOption(comboBoxPlayerManagement, selectedPlayerId);
            SelectOption(comboBoxTransferSeason, selectedTransferSeason);
            await ReloadAllAsync();
        }
        finally
        {
            _isLoading = false;
        }
    }

    private static string GetTextValue(IReadOnlyDictionary<string, object?> values, string fieldName)
    {
        return values.TryGetValue(fieldName, out var value) ? value?.ToString()?.Trim() ?? string.Empty : string.Empty;
    }

    private static int? GetIntTextValue(IReadOnlyDictionary<string, object?> values, string fieldName)
    {
        return int.TryParse(GetTextValue(values, fieldName), out var value) ? value : null;
    }

    private static DateOnly GetDateValue(IReadOnlyDictionary<string, object?> values, string fieldName)
    {
        return values.TryGetValue(fieldName, out var value) && value is DateOnly date ? date : default;
    }

    private static bool TryGetDecimalValue(
        IReadOnlyDictionary<string, object?> values,
        string fieldName,
        out decimal? value)
    {
        var text = GetTextValue(values, fieldName);

        if (string.IsNullOrWhiteSpace(text))
        {
            value = null;
            return true;
        }

        if (decimal.TryParse(text, out var parsedValue))
        {
            value = parsedValue;
            return true;
        }

        value = null;
        return false;
    }

    private static ServiceResultDto CreateFailure(string fieldName, string message)
    {
        return new ServiceResultDto
        {
            IsSuccess = false,
            Errors =
            [
                new ValidationErrorDto
                {
                    FieldName = fieldName,
                    Message = message
                }
            ]
        };
    }

    private void ShowPage(Panel page, Button navigationButton, string title)
    {
        foreach (var panel in panelContent.Controls.OfType<Panel>()) panel.Visible = false;
        foreach (var button in panelSidebar.Controls.OfType<Button>())
        {
            button.BackColor = Color.FromArgb(16, 52, 91);
            button.ForeColor = Color.FromArgb(210, 225, 241);
        }

        page.Visible = true;
        page.BringToFront();
        navigationButton.BackColor = Color.FromArgb(37, 93, 143);
        navigationButton.ForeColor = Color.White;
        labelPageTitle.Text = title;
    }
}
