namespace ProjectGasStation.Forms;

partial class FormFuelReport
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        labelFilePath = new Label();
        textBoxFilePath = new TextBox();
        buttonSelectFilePath = new Button();
        labelFuel = new Label();
        comboBoxFuel = new ComboBox();
        labelDateBegin = new Label();
        dateTimePickerDateBegin = new DateTimePicker();
        labelDateEnd = new Label();
        dateTimePickerDateEnd = new DateTimePicker();
        buttonMakeReport = new Button();
        SuspendLayout();
        // 
        // labelFilePath
        // 
        labelFilePath.AutoSize = true;
        labelFilePath.Location = new Point(20, 25);
        labelFilePath.Name = "labelFilePath";
        labelFilePath.Size = new Size(112, 20);
        labelFilePath.TabIndex = 0;
        labelFilePath.Text = "Путь до файла:";
        // 
        // textBoxFilePath
        // 
        textBoxFilePath.Location = new Point(150, 22);
        textBoxFilePath.Name = "textBoxFilePath";
        textBoxFilePath.ReadOnly = true;
        textBoxFilePath.Size = new Size(230, 27);
        textBoxFilePath.TabIndex = 1;
        // 
        // buttonSelectFilePath
        // 
        buttonSelectFilePath.Location = new Point(386, 21);
        buttonSelectFilePath.Name = "buttonSelectFilePath";
        buttonSelectFilePath.Size = new Size(40, 29);
        buttonSelectFilePath.TabIndex = 2;
        buttonSelectFilePath.Text = "...";
        buttonSelectFilePath.UseVisualStyleBackColor = true;
        buttonSelectFilePath.Click += ButtonSelectFilePath_Click;
        // 
        // labelFuel
        // 
        labelFuel.AutoSize = true;
        labelFuel.Location = new Point(20, 70);
        labelFuel.Name = "labelFuel";
        labelFuel.Size = new Size(76, 20);
        labelFuel.TabIndex = 3;
        labelFuel.Text = "Топливо:";
        // 
        // comboBoxFuel
        // 
        comboBoxFuel.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxFuel.FormattingEnabled = true;
        comboBoxFuel.Location = new Point(150, 67);
        comboBoxFuel.Name = "comboBoxFuel";
        comboBoxFuel.Size = new Size(276, 28);
        comboBoxFuel.TabIndex = 4;
        // 
        // labelDateBegin
        // 
        labelDateBegin.AutoSize = true;
        labelDateBegin.Location = new Point(20, 115);
        labelDateBegin.Name = "labelDateBegin";
        labelDateBegin.Size = new Size(97, 20);
        labelDateBegin.TabIndex = 5;
        labelDateBegin.Text = "Дата начала:";
        // 
        // dateTimePickerDateBegin
        // 
        dateTimePickerDateBegin.Location = new Point(150, 110);
        dateTimePickerDateBegin.Name = "dateTimePickerDateBegin";
        dateTimePickerDateBegin.Size = new Size(276, 27);
        dateTimePickerDateBegin.TabIndex = 6;
        // 
        // labelDateEnd
        // 
        labelDateEnd.AutoSize = true;
        labelDateEnd.Location = new Point(20, 160);
        labelDateEnd.Name = "labelDateEnd";
        labelDateEnd.Size = new Size(123, 20);
        labelDateEnd.TabIndex = 7;
        labelDateEnd.Text = "Дата окончания:";
        // 
        // dateTimePickerDateEnd
        // 
        dateTimePickerDateEnd.Location = new Point(150, 155);
        dateTimePickerDateEnd.Name = "dateTimePickerDateEnd";
        dateTimePickerDateEnd.Size = new Size(276, 27);
        dateTimePickerDateEnd.TabIndex = 8;
        // 
        // buttonMakeReport
        // 
        buttonMakeReport.Location = new Point(150, 205);
        buttonMakeReport.Name = "buttonMakeReport";
        buttonMakeReport.Size = new Size(180, 35);
        buttonMakeReport.TabIndex = 9;
        buttonMakeReport.Text = "Сформировать";
        buttonMakeReport.UseVisualStyleBackColor = true;
        buttonMakeReport.Click += ButtonMakeReport_Click;
        // 
        // FormFuelReport
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(448, 262);
        Controls.Add(buttonMakeReport);
        Controls.Add(dateTimePickerDateEnd);
        Controls.Add(labelDateEnd);
        Controls.Add(dateTimePickerDateBegin);
        Controls.Add(labelDateBegin);
        Controls.Add(comboBoxFuel);
        Controls.Add(labelFuel);
        Controls.Add(buttonSelectFilePath);
        Controls.Add(textBoxFilePath);
        Controls.Add(labelFilePath);
        Name = "FormFuelReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Движение топлива";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelFilePath;
    private TextBox textBoxFilePath;
    private Button buttonSelectFilePath;
    private Label labelFuel;
    private ComboBox comboBoxFuel;
    private Label labelDateBegin;
    private DateTimePicker dateTimePickerDateBegin;
    private Label labelDateEnd;
    private DateTimePicker dateTimePickerDateEnd;
    private Button buttonMakeReport;
}
