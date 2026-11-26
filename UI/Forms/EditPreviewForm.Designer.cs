namespace UI.Forms;

partial class EditPreviewForm
{
    private System.ComponentModel.IContainer components = null;
    private Label labelTitle;
    private Label labelHint;
    private FlowLayoutPanel flowLayoutPanelFields;
    private Label labelValidation;
    private Button buttonCancel;
    private Button buttonSave;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        labelTitle = new Label();
        labelHint = new Label();
        flowLayoutPanelFields = new FlowLayoutPanel();
        labelValidation = new Label();
        buttonCancel = new Button();
        buttonSave = new Button();
        SuspendLayout();
        // 
        // labelTitle
        // 
        labelTitle.AutoSize = true;
        labelTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        labelTitle.ForeColor = Color.FromArgb(24, 54, 86);
        labelTitle.Location = new Point(28, 22);
        labelTitle.Name = "labelTitle";
        labelTitle.Size = new Size(186, 30);
        labelTitle.TabIndex = 0;
        labelTitle.Text = "Додавання запису";
        // 
        // labelHint
        // 
        labelHint.AutoSize = true;
        labelHint.ForeColor = Color.FromArgb(93, 108, 125);
        labelHint.Location = new Point(30, 61);
        labelHint.Name = "labelHint";
        labelHint.Size = new Size(357, 19);
        labelHint.TabIndex = 1;
        labelHint.Text = "Макет форми. Збереження даних буде додане пізніше.";
        // 
        // flowLayoutPanelFields
        // 
        flowLayoutPanelFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        flowLayoutPanelFields.AutoScroll = false;
        flowLayoutPanelFields.FlowDirection = FlowDirection.TopDown;
        flowLayoutPanelFields.Location = new Point(40, 104);
        flowLayoutPanelFields.Name = "flowLayoutPanelFields";
        flowLayoutPanelFields.Size = new Size(360, 400);
        flowLayoutPanelFields.TabIndex = 2;
        flowLayoutPanelFields.WrapContents = false;
        // 
        // labelValidation
        // 
        labelValidation.AutoSize = false;
        labelValidation.ForeColor = Color.Firebrick;
        labelValidation.Location = new Point(40, 516);
        labelValidation.Name = "labelValidation";
        labelValidation.Size = new Size(360, 36);
        labelValidation.TabIndex = 3;
        labelValidation.Text = "Місце для повідомлень перевірки даних.";
        labelValidation.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // buttonCancel
        // 
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        buttonCancel.FlatStyle = FlatStyle.Flat;
        buttonCancel.Location = new Point(40, 522);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(130, 44);
        buttonCancel.TabIndex = 4;
        buttonCancel.Text = "Скасувати";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.Click += buttonCancel_Click;
        // 
        // buttonSave
        // 
        buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        buttonSave.BackColor = Color.FromArgb(37, 93, 143);
        buttonSave.FlatAppearance.BorderSize = 0;
        buttonSave.FlatStyle = FlatStyle.Flat;
        buttonSave.ForeColor = Color.White;
        buttonSave.Location = new Point(270, 522);
        buttonSave.Name = "buttonSave";
        buttonSave.Size = new Size(130, 44);
        buttonSave.TabIndex = 5;
        buttonSave.Text = "Зберегти";
        buttonSave.UseVisualStyleBackColor = false;
        buttonSave.Click += buttonSave_Click;
        // 
        // EditPreviewForm
        // 
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(440, 590);
        Controls.Add(buttonSave);
        Controls.Add(buttonCancel);
        Controls.Add(labelValidation);
        Controls.Add(flowLayoutPanelFields);
        Controls.Add(labelHint);
        Controls.Add(labelTitle);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(456, 600);
        Name = "EditPreviewForm";
        StartPosition = FormStartPosition.CenterParent;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
