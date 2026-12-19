namespace ProjectGasStation.Forms;

partial class FormSupplier
{
    private System.ComponentModel.IContainer components = null;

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
        labelName = new Label();
        textBoxName = new TextBox();
        labelPhone = new Label();
        textBoxPhone = new TextBox();
        labelAddress = new Label();
        textBoxAddress = new TextBox();
        buttonSave = new Button();
        buttonCancel = new Button();
        SuspendLayout();
        labelName.AutoSize = true;
        labelName.Location = new Point(12, 18);
        labelName.Name = "labelName";
        labelName.Size = new Size(140, 20);
        labelName.TabIndex = 0;
        labelName.Text = "Название:";
        textBoxName.Location = new Point(170, 15);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(260, 27);
        textBoxName.TabIndex = 1;
        labelPhone.AutoSize = true;
        labelPhone.Location = new Point(12, 58);
        labelPhone.Name = "labelPhone";
        labelPhone.Size = new Size(140, 20);
        labelPhone.TabIndex = 2;
        labelPhone.Text = "Телефон:";
        textBoxPhone.Location = new Point(170, 55);
        textBoxPhone.Name = "textBoxPhone";
        textBoxPhone.Size = new Size(260, 27);
        textBoxPhone.TabIndex = 3;
        labelAddress.AutoSize = true;
        labelAddress.Location = new Point(12, 98);
        labelAddress.Name = "labelAddress";
        labelAddress.Size = new Size(140, 20);
        labelAddress.TabIndex = 4;
        labelAddress.Text = "Адрес:";
        textBoxAddress.Location = new Point(170, 95);
        textBoxAddress.Multiline = true;
        textBoxAddress.Name = "textBoxAddress";
        textBoxAddress.Size = new Size(260, 70);
        textBoxAddress.TabIndex = 5;
        buttonSave.Location = new Point(60, 185);
        buttonSave.Name = "buttonSave";
        buttonSave.Size = new Size(120, 34);
        buttonSave.TabIndex = 6;
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = true;
        buttonSave.Click += ButtonSave_Click;
        buttonCancel.Location = new Point(260, 185);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(120, 34);
        buttonCancel.TabIndex = 7;
        buttonCancel.Text = "Отмена";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.Click += ButtonCancel_Click;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(444, 235);
        Controls.Add(buttonCancel);
        Controls.Add(buttonSave);
        Controls.Add(textBoxAddress);
        Controls.Add(labelAddress);
        Controls.Add(textBoxPhone);
        Controls.Add(labelPhone);
        Controls.Add(textBoxName);
        Controls.Add(labelName);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormSupplier";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Поставщик";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelName;
    private TextBox textBoxName;
    private Label labelPhone;
    private TextBox textBoxPhone;
    private Label labelAddress;
    private TextBox textBoxAddress;
    private Button buttonSave;
    private Button buttonCancel;
}
