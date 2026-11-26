using Services.Dtos;
using Services.Implementations;

namespace UI.Forms;

public partial class EditPreviewForm : Form
{
    private readonly LookupService? _lookupService;
    private readonly Func<IReadOnlyDictionary<string, object?>, Task<ServiceResultDto>>? _saveHandler;
    private readonly Dictionary<string, Label> _validationLabels = new();
    private bool _isUpdatingMatchClubSelection;
    private bool _isUpdatingTransferPlayerSelection;

    public EditPreviewForm(string caption, params string[] fields)
        : this(null, null, caption, fields)
    {
    }

    public EditPreviewForm(
        LookupService? lookupService,
        Func<IReadOnlyDictionary<string, object?>, Task<ServiceResultDto>>? saveHandler,
        string caption,
        params string[] fields)
    {
        _lookupService = lookupService;
        _saveHandler = saveHandler;

        InitializeComponent();
        Text = caption;
        labelTitle.Text = caption;
        labelHint.Text = "Заповніть поля форми.";

        var formHeight = Math.Max(575, fields.Length * 85 + 235);
        ClientSize = new Size(440, formHeight);
        flowLayoutPanelFields.Size = new Size(360, fields.Length * 85);
        labelValidation.Visible = false;
        buttonCancel.Location = new Point(40, formHeight - 68);
        buttonSave.Location = new Point(270, formHeight - 68);

        foreach (var field in fields)
        {
            AddField(field);
        }

        Load += EditPreviewForm_Load;
    }

    private async void EditPreviewForm_Load(object? sender, EventArgs e)
    {
        if (_lookupService is null)
        {
            return;
        }

        foreach (var comboBox in flowLayoutPanelFields.Controls.OfType<ComboBox>())
        {
            if (comboBox.Tag is not string field)
            {
                continue;
            }

            var options = await GetOptionsAsync(field);
            BindOptions(comboBox, options, IsOptionalLookup(field));
        }

        ConfigureMatchClubSelection();
        await ConfigureTransferPlayerSelectionAsync();
    }

    private void AddField(string field)
    {
        var label = new Label
        {
            AutoSize = true,
            Margin = new Padding(0, 5, 0, 4),
            Text = field
        };
        var input = CreateInput(field);
        input.Margin = new Padding(0);
        input.Name = field;
        input.Width = 360;

        var validation = new Label
        {
            AutoSize = false,
            ForeColor = Color.Firebrick,
            Height = 20,
            Margin = new Padding(0, 0, 0, 4),
            Text = string.Empty,
            Width = 360
        };

        flowLayoutPanelFields.Controls.Add(label);
        flowLayoutPanelFields.Controls.Add(input);
        flowLayoutPanelFields.Controls.Add(validation);
        _validationLabels[field] = validation;
    }

    private async Task<List<SelectOptionDto>> GetOptionsAsync(string field)
    {
        if (_lookupService is null)
        {
            return [];
        }

        if (field.Equals("Гравець", StringComparison.OrdinalIgnoreCase))
        {
            return await _lookupService.GetTransferPlayerOptionsAsync();
        }

        if (field.Contains("гравець", StringComparison.OrdinalIgnoreCase))
        {
            return await _lookupService.GetPlayerOptionsAsync();
        }

        if (field.Contains("клуб", StringComparison.OrdinalIgnoreCase))
        {
            return await _lookupService.GetClubOptionsAsync();
        }

        if (field.Contains("Країна", StringComparison.OrdinalIgnoreCase))
        {
            return await _lookupService.GetCountryOptionsAsync();
        }

        if (field.Contains("Стадіон", StringComparison.OrdinalIgnoreCase))
        {
            return await _lookupService.GetStadiumOptionsAsync();
        }

        if (field.Contains("Змагання", StringComparison.OrdinalIgnoreCase))
        {
            return await _lookupService.GetCompetitionOptionsAsync();
        }

        if (field.Contains("Позиція", StringComparison.OrdinalIgnoreCase))
        {
            return await _lookupService.GetPositionOptionsAsync();
        }

        return [];
    }

    private static Control CreateInput(string field)
    {
        if (field.Contains("Дата", StringComparison.OrdinalIgnoreCase))
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Height = 30
            };
        }

        if (RequiresLookup(field))
        {
            return new ComboBox
            {
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownHeight = 300,
                DropDownStyle = ComboBoxStyle.DropDown,
                FormattingEnabled = true,
                Height = 30,
                IntegralHeight = false,
                MaxDropDownItems = 10,
                Tag = field
            };
        }

        return new TextBox { Height = 30 };
    }

    private static bool RequiresLookup(string field)
    {
        if (field.Contains("Код клубу", StringComparison.OrdinalIgnoreCase) ||
            field.Contains("Код змагання", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return field.Contains("гравець", StringComparison.OrdinalIgnoreCase) ||
               field.Contains("клуб", StringComparison.OrdinalIgnoreCase) ||
               field.Contains("Країна", StringComparison.OrdinalIgnoreCase) ||
               field.Contains("Стадіон", StringComparison.OrdinalIgnoreCase) ||
               field.Contains("Змагання", StringComparison.OrdinalIgnoreCase) ||
               field.Contains("Позиція", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsOptionalLookup(string field)
    {
        return field.Contains("Поточний клуб", StringComparison.OrdinalIgnoreCase) ||
               field.Contains("необов’язково", StringComparison.OrdinalIgnoreCase);
    }

    private static void BindOptions(ComboBox comboBox, List<SelectOptionDto> options, bool isOptional)
    {
        if (isOptional)
        {
            options.Insert(0, new SelectOptionDto
            {
                Value = string.Empty,
                Text = "Не вказано"
            });
        }

        comboBox.DataSource = null;
        comboBox.DisplayMember = nameof(SelectOptionDto.Text);
        comboBox.ValueMember = nameof(SelectOptionDto.Value);
        comboBox.DataSource = options;

        if (options.Count > 0)
        {
            comboBox.SelectedIndex = 0;
        }
    }

    private void ConfigureMatchClubSelection()
    {
        var homeClubComboBox = FindComboBox("Домашній клуб");
        var awayClubComboBox = FindComboBox("Гостьовий клуб");

        if (homeClubComboBox is null || awayClubComboBox is null)
        {
            return;
        }

        homeClubComboBox.SelectedIndexChanged += matchClubComboBox_SelectedIndexChanged;
        awayClubComboBox.SelectedIndexChanged += matchClubComboBox_SelectedIndexChanged;
        SelectDifferentAwayClub(homeClubComboBox, awayClubComboBox);
    }

    private async Task ConfigureTransferPlayerSelectionAsync()
    {
        var playerComboBox = FindComboBox("Гравець");
        var fromClubComboBox = FindComboBox("Клуб відправлення");

        if (playerComboBox is null || fromClubComboBox is null)
        {
            return;
        }

        fromClubComboBox.Enabled = false;
        playerComboBox.SelectedIndexChanged += transferPlayerComboBox_SelectedIndexChanged;
        await SetTransferFromClubAsync(playerComboBox, fromClubComboBox);
    }

    private async void transferPlayerComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingTransferPlayerSelection ||
            sender is not ComboBox playerComboBox)
        {
            return;
        }

        var fromClubComboBox = FindComboBox("Клуб відправлення");

        if (fromClubComboBox is null)
        {
            return;
        }

        await SetTransferFromClubAsync(playerComboBox, fromClubComboBox);
    }

    private async Task SetTransferFromClubAsync(ComboBox playerComboBox, ComboBox fromClubComboBox)
    {
        if (_lookupService is null ||
            playerComboBox.SelectedItem is not SelectOptionDto playerOption ||
            !int.TryParse(playerOption.Value, out var playerId))
        {
            BindOptions(fromClubComboBox, [], false);
            return;
        }

        _isUpdatingTransferPlayerSelection = true;

        try
        {
            var currentClub = await _lookupService.GetCurrentClubOptionAsync(playerId);
            var options = currentClub is null
                ? new List<SelectOptionDto>()
                : new List<SelectOptionDto> { currentClub };
            BindOptions(fromClubComboBox, options, false);
        }
        finally
        {
            _isUpdatingTransferPlayerSelection = false;
        }
    }

    private void matchClubComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingMatchClubSelection)
        {
            return;
        }

        var homeClubComboBox = FindComboBox("Домашній клуб");
        var awayClubComboBox = FindComboBox("Гостьовий клуб");

        if (homeClubComboBox is null || awayClubComboBox is null)
        {
            return;
        }

        SelectDifferentAwayClub(homeClubComboBox, awayClubComboBox);
    }

    private void SelectDifferentAwayClub(ComboBox homeClubComboBox, ComboBox awayClubComboBox)
    {
        if (homeClubComboBox.SelectedItem is not SelectOptionDto homeClub ||
            awayClubComboBox.SelectedItem is not SelectOptionDto awayClub ||
            homeClub.Value != awayClub.Value ||
            awayClubComboBox.Items.Count < 2)
        {
            return;
        }

        _isUpdatingMatchClubSelection = true;

        try
        {
            awayClubComboBox.SelectedIndex = homeClubComboBox.SelectedIndex == 0 ? 1 : 0;
        }
        finally
        {
            _isUpdatingMatchClubSelection = false;
        }
    }

    private ComboBox? FindComboBox(string fieldName)
    {
        return flowLayoutPanelFields.Controls
            .OfType<ComboBox>()
            .FirstOrDefault(comboBox => comboBox.Name == fieldName);
    }

    private async void buttonSave_Click(object? sender, EventArgs e)
    {
        if (_saveHandler is null)
        {
            DialogResult = DialogResult.OK;
            return;
        }

        ClearValidationMessages();
        buttonSave.Enabled = false;

        try
        {
            var result = await _saveHandler(GetValues());

            if (result.IsSuccess)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            ShowValidationMessages(result);
        }
        catch (Exception exception)
        {
            labelValidation.Visible = true;
            labelValidation.Text = "Не вдалося зберегти дані: " + exception.Message;
        }
        finally
        {
            buttonSave.Enabled = true;
        }
    }

    private IReadOnlyDictionary<string, object?> GetValues()
    {
        var values = new Dictionary<string, object?>();

        foreach (Control control in flowLayoutPanelFields.Controls)
        {
            if (string.IsNullOrWhiteSpace(control.Name))
            {
                continue;
            }

            if (control is TextBox textBox)
            {
                values[control.Name] = textBox.Text.Trim();
            }
            else if (control is ComboBox comboBox)
            {
                values[control.Name] = comboBox.SelectedItem is SelectOptionDto option
                    ? option.Value
                    : comboBox.Text.Trim();
            }
            else if (control is DateTimePicker dateTimePicker)
            {
                values[control.Name] = DateOnly.FromDateTime(dateTimePicker.Value.Date);
            }
        }

        return values;
    }

    private void ClearValidationMessages()
    {
        labelValidation.Visible = false;
        labelValidation.Text = string.Empty;

        foreach (var label in _validationLabels.Values)
        {
            label.Text = string.Empty;
        }
    }

    private void ShowValidationMessages(ServiceResultDto result)
    {
        foreach (var error in result.Errors)
        {
            if (_validationLabels.TryGetValue(error.FieldName, out var label))
            {
                label.Text = error.Message;
            }
            else
            {
                labelValidation.Visible = true;
                labelValidation.Text = error.Message;
            }
        }
    }

    private void buttonCancel_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
