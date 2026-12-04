namespace ProjectGasStation.Forms;

partial class FormSalesDistributionReport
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
        buttonSelectFileName = new Button();
        labelFileName = new Label();
        labelDate = new Label();
        dateTimePicker = new DateTimePicker();
        buttonCreate = new Button();
        SuspendLayout();
        // 
        // buttonSelectFileName
        // 
        buttonSelectFileName.Location = new Point(20, 20);
        buttonSelectFileName.Name = "buttonSelectFileName";
        buttonSelectFileName.Size = new Size(120, 32);
        buttonSelectFileName.TabIndex = 0;
        buttonSelectFileName.Text = "Выбрать файл";
        buttonSelectFileName.UseVisualStyleBackColor = true;
        buttonSelectFileName.Click += ButtonSelectFileName_Click;
        // 
        // labelFileName
        // 
        labelFileName.AutoSize = true;
        labelFileName.Location = new Point(150, 26);
        labelFileName.Name = "labelFileName";
        labelFileName.Size = new Size(124, 20);
        labelFileName.TabIndex = 1;
        labelFileName.Text = "Файл не выбран";
        // 
        // labelDate
        // 
        labelDate.AutoSize = true;
        labelDate.Location = new Point(20, 75);
        labelDate.Name = "labelDate";
        labelDate.Size = new Size(44, 20);
        labelDate.TabIndex = 2;
        labelDate.Text = "Дата:";
        // 
        // dateTimePicker
        // 
        dateTimePicker.Location = new Point(80, 70);
        dateTimePicker.Name = "dateTimePicker";
        dateTimePicker.Size = new Size(250, 27);
        dateTimePicker.TabIndex = 3;
        // 
        // buttonCreate
        // 
        buttonCreate.Location = new Point(80, 120);
        buttonCreate.Name = "buttonCreate";
        buttonCreate.Size = new Size(180, 35);
        buttonCreate.TabIndex = 4;
        buttonCreate.Text = "Сформировать";
        buttonCreate.UseVisualStyleBackColor = true;
        buttonCreate.Click += ButtonCreate_Click;
        // 
        // FormSalesDistributionReport
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(360, 180);
        Controls.Add(buttonCreate);
        Controls.Add(dateTimePicker);
        Controls.Add(labelDate);
        Controls.Add(labelFileName);
        Controls.Add(buttonSelectFileName);
        Name = "FormSalesDistributionReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Распределение продаж топлива";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button buttonSelectFileName;
    private Label labelFileName;
    private Label labelDate;
    private DateTimePicker dateTimePicker;
    private Button buttonCreate;
}
