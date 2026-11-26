using Services.Dtos;
using Services.Dtos.Requests;
using Services.Implementations;

namespace UI.Forms;

public partial class CompetitionDetailsForm : Form
{
    private const int PageSize = 20;
    private readonly CompetitionService? _competitionService;
    private readonly LookupService? _lookupService;
    private readonly string? _competitionId;
    private CompetitionDetailsDto? _details;
    private int _page = 1;

    public CompetitionDetailsForm()
    {
        InitializeComponent();
        UpdatePageLabel();
    }

    public CompetitionDetailsForm(
        CompetitionService? competitionService,
        LookupService? lookupService,
        string competitionId)
        : this()
    {
        _competitionService = competitionService;
        _lookupService = lookupService;
        _competitionId = competitionId;
        Load += CompetitionDetailsForm_Load;
    }

    private async void CompetitionDetailsForm_Load(object? sender, EventArgs e)
    {
        if (_competitionService is null || string.IsNullOrWhiteSpace(_competitionId))
        {
            return;
        }

        await ReloadDetailsAsync();
    }

    private void buttonPrevious_Click(object? sender, EventArgs e)
    {
        if (_page <= 1)
        {
            return;
        }

        _page--;
        LoadClubs();
    }

    private void buttonNext_Click(object? sender, EventArgs e)
    {
        if (_details is null || _page >= GetTotalPages())
        {
            return;
        }

        _page++;
        LoadClubs();
    }

    private void LoadClubs()
    {
        if (_details is null)
        {
            return;
        }

        dataGridViewClubs.Rows.Clear();

        foreach (var club in _details.Clubs.Skip((_page - 1) * PageSize).Take(PageSize))
        {
            var rowIndex = dataGridViewClubs.Rows.Add(
                club.ClubName,
                club.StadiumName ?? "—",
                club.CoachName ?? "—",
                club.PlayerCount);
            dataGridViewClubs.Rows[rowIndex].Tag = club.ClubId;
        }

        dataGridViewClubs.ClearSelection();
        buttonRemoveClub.Enabled = false;
        UpdatePageLabel();
    }

    private async Task ReloadDetailsAsync()
    {
        if (_competitionService is null || string.IsNullOrWhiteSpace(_competitionId))
        {
            return;
        }

        _details = await _competitionService.GetDetailsAsync(_competitionId);

        if (_details is null)
        {
            MessageBox.Show("Змагання не знайдено.", "FootballTransfer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
            return;
        }

        _page = Math.Min(_page, GetTotalPages());
        labelTitle.Text = _details.Name;
        labelInformation.Text = $"Код: {_details.CompetitionCode ?? _details.CompetitionId}  •  Країна: {_details.CountryName ?? "Міжнародне"}\r\nТип: {_details.Type ?? "—"}";
        LoadClubs();
        await LoadAvailableClubsAsync();
    }

    private async Task LoadAvailableClubsAsync()
    {
        if (_lookupService is null || _details is null)
        {
            return;
        }

        var existingClubIds = _details.Clubs
            .Select(club => club.ClubId)
            .ToHashSet();
        var availableClubs = (await _lookupService.GetClubOptionsAsync())
            .Where(club => int.TryParse(club.Value, out var clubId) && !existingClubIds.Contains(clubId))
            .ToList();

        comboBoxAvailableClubs.DataSource = null;
        comboBoxAvailableClubs.Items.Clear();
        comboBoxAvailableClubs.Enabled = availableClubs.Count > 0;
        buttonAddClub.Enabled = availableClubs.Count > 0;

        if (availableClubs.Count == 0)
        {
            comboBoxAvailableClubs.Text = "Усі клуби вже додані";
            return;
        }

        comboBoxAvailableClubs.DisplayMember = nameof(SelectOptionDto.Text);
        comboBoxAvailableClubs.ValueMember = nameof(SelectOptionDto.Value);
        comboBoxAvailableClubs.DataSource = availableClubs;
    }

    private async void buttonAddClub_Click(object? sender, EventArgs e)
    {
        if (_competitionService is null ||
            string.IsNullOrWhiteSpace(_competitionId) ||
            comboBoxAvailableClubs.SelectedItem is not SelectOptionDto club ||
            !int.TryParse(club.Value, out var clubId))
        {
            MessageBox.Show("Оберіть клуб зі списку.", "Перевірка даних", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = await _competitionService.AssignClubAsync(new AssignClubToCompetitionRequestDto
        {
            ClubId = clubId,
            CompetitionId = _competitionId
        });

        await HandleResultAsync(result);
    }

    private async void buttonRemoveClub_Click(object? sender, EventArgs e)
    {
        if (_competitionService is null ||
            string.IsNullOrWhiteSpace(_competitionId) ||
            dataGridViewClubs.SelectedRows.Count != 1 ||
            dataGridViewClubs.SelectedRows[0].Tag is not int clubId)
        {
            MessageBox.Show("Спочатку виберіть клуб у таблиці.", "Перевірка даних", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var clubName = dataGridViewClubs.SelectedRows[0].Cells[0].Value?.ToString() ?? "вибраний клуб";
        var answer = MessageBox.Show(
            $"Прибрати клуб «{clubName}» зі змагання?",
            "Підтвердження",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        var result = await _competitionService.RemoveClubAsync(new RemoveClubFromCompetitionRequestDto
        {
            ClubId = clubId,
            CompetitionId = _competitionId
        });

        await HandleResultAsync(result);
    }

    private async Task HandleResultAsync(ServiceResultDto result)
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

        await ReloadDetailsAsync();
    }

    private void dataGridViewClubs_SelectionChanged(object? sender, EventArgs e)
    {
        buttonRemoveClub.Enabled = dataGridViewClubs.SelectedRows.Count == 1;
    }

    private void buttonClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void UpdatePageLabel()
    {
        labelPage.Text = $"Сторінка {_page} з {GetTotalPages()}";
    }

    private int GetTotalPages()
    {
        if (_details is null)
        {
            return 1;
        }

        return Math.Max(1, (int)Math.Ceiling(_details.Clubs.Count / (double)PageSize));
    }
}
