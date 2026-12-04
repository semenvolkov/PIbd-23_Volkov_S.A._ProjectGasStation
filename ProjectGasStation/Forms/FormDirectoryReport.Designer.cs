namespace ProjectGasStation.Forms;

partial class FormDirectoryReport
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
        checkBoxFuels = new CheckBox();
        checkBoxSellers = new CheckBox();
        checkBoxSuppliers = new CheckBox();
        buttonBuild = new Button();
        SuspendLayout();
        // 
        // checkBoxFuels
        // 
        checkBoxFuels.AutoSize = true;
        checkBoxFuels.Location = new Point(30, 25);
        checkBoxFuels.Name = "checkBoxFuels";
        checkBoxFuels.Size = new Size(64, 24);
        checkBoxFuels.TabIndex = 0;
        checkBoxFuels.Text = "ГСМ";
        checkBoxFuels.UseVisualStyleBackColor = true;
        // 
        // checkBoxSellers
        // 
        checkBoxSellers.AutoSize = true;
        checkBoxSellers.Location = new Point(30, 60);
        checkBoxSellers.Name = "checkBoxSellers";
        checkBoxSellers.Size = new Size(100, 24);
        checkBoxSellers.TabIndex = 1;
        checkBoxSellers.Text = "Продавцы";
        checkBoxSellers.UseVisualStyleBackColor = true;
        // 
        // checkBoxSuppliers
        // 
        checkBoxSuppliers.AutoSize = true;
        checkBoxSuppliers.Location = new Point(30, 95);
        checkBoxSuppliers.Name = "checkBoxSuppliers";
        checkBoxSuppliers.Size = new Size(117, 24);
        checkBoxSuppliers.TabIndex = 2;
        checkBoxSuppliers.Text = "Поставщики";
        checkBoxSuppliers.UseVisualStyleBackColor = true;
        // 
        // buttonBuild
        // 
        buttonBuild.Location = new Point(30, 140);
        buttonBuild.Name = "buttonBuild";
        buttonBuild.Size = new Size(200, 35);
        buttonBuild.TabIndex = 3;
        buttonBuild.Text = "Сформировать";
        buttonBuild.UseVisualStyleBackColor = true;
        buttonBuild.Click += ButtonBuild_Click;
        // 
        // FormDirectoryReport
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(262, 198);
        Controls.Add(buttonBuild);
        Controls.Add(checkBoxSuppliers);
        Controls.Add(checkBoxSellers);
        Controls.Add(checkBoxFuels);
        Name = "FormDirectoryReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Выгрузка справочников";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private CheckBox checkBoxFuels;
    private CheckBox checkBoxSellers;
    private CheckBox checkBoxSuppliers;
    private Button buttonBuild;
}
