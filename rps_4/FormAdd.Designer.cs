namespace _4rps
{
  partial class FormAdd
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
      label1 = new Label();
      label2 = new Label();
      label3 = new Label();
      label4 = new Label();
      label5 = new Label();
      label6 = new Label();
      txtName = new TextBox();
      cmbType = new ComboBox();
      txtWeight = new TextBox();
      txtDistance = new TextBox();
      buttonAdd1 = new Button();
      buttonExit = new Button();
      SuspendLayout();
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Font = new Font("Consolas", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
      label1.ForeColor = Color.FromArgb(64, 0, 64);
      label1.Location = new Point(37, 48);
      label1.Name = "label1";
      label1.Size = new Size(435, 66);
      label1.TabIndex = 1;
      label1.Text = "Естественные астрономические\r\nобъекты";
      // 
      // label2
      // 
      label2.AutoSize = true;
      label2.Font = new Font("Consolas", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
      label2.ForeColor = Color.FromArgb(64, 0, 64);
      label2.Location = new Point(39, 144);
      label2.Name = "label2";
      label2.Size = new Size(373, 23);
      label2.TabIndex = 2;
      label2.Text = "добавление/редактирование объекта";
      // 
      // label3
      // 
      label3.AutoSize = true;
      label3.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
      label3.ForeColor = Color.FromArgb(64, 0, 64);
      label3.Location = new Point(39, 245);
      label3.Name = "label3";
      label3.Size = new Size(131, 23);
      label3.TabIndex = 3;
      label3.Text = "Тип объекта";
      // 
      // label4
      // 
      label4.AutoSize = true;
      label4.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
      label4.ForeColor = Color.FromArgb(64, 0, 64);
      label4.Location = new Point(39, 192);
      label4.Name = "label4";
      label4.Size = new Size(98, 23);
      label4.TabIndex = 4;
      label4.Text = "Название";
      // 
      // label5
      // 
      label5.AutoSize = true;
      label5.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
      label5.ForeColor = Color.FromArgb(64, 0, 64);
      label5.Location = new Point(39, 291);
      label5.Name = "label5";
      label5.Size = new Size(120, 23);
      label5.TabIndex = 5;
      label5.Text = "Масса (кг)";
      // 
      // label6
      // 
      label6.AutoSize = true;
      label6.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
      label6.ForeColor = Color.FromArgb(64, 0, 64);
      label6.Location = new Point(39, 344);
      label6.Name = "label6";
      label6.Size = new Size(219, 46);
      label6.TabIndex = 6;
      label6.Text = "Расстояние до Земли\r\n(св.г)";
      label6.Click += label6_Click;
      // 
      // txtName
      // 
      txtName.Location = new Point(184, 189);
      txtName.Margin = new Padding(3, 4, 3, 4);
      txtName.Name = "txtName";
      txtName.Size = new Size(230, 31);
      txtName.TabIndex = 7;
      // 
      // cmbType
      // 
      cmbType.FormattingEnabled = true;
      cmbType.Location = new Point(191, 239);
      cmbType.Margin = new Padding(3, 4, 3, 4);
      cmbType.Name = "cmbType";
      cmbType.Size = new Size(223, 33);
      cmbType.TabIndex = 8;
      // 
      // txtWeight
      // 
      txtWeight.Location = new Point(191, 291);
      txtWeight.Margin = new Padding(3, 4, 3, 4);
      txtWeight.Name = "txtWeight";
      txtWeight.Size = new Size(223, 31);
      txtWeight.TabIndex = 9;
      // 
      // txtDistance
      // 
      txtDistance.Location = new Point(279, 344);
      txtDistance.Margin = new Padding(3, 4, 3, 4);
      txtDistance.Name = "txtDistance";
      txtDistance.Size = new Size(135, 31);
      txtDistance.TabIndex = 10;
      // 
      // buttonAdd1
      // 
      buttonAdd1.BackColor = Color.Silver;
      buttonAdd1.FlatAppearance.BorderColor = Color.FromArgb(64, 0, 64);
      buttonAdd1.FlatAppearance.BorderSize = 5;
      buttonAdd1.Font = new Font("Consolas", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
      buttonAdd1.ForeColor = Color.FromArgb(64, 0, 64);
      buttonAdd1.Location = new Point(43, 451);
      buttonAdd1.Margin = new Padding(3, 4, 3, 4);
      buttonAdd1.Name = "buttonAdd1";
      buttonAdd1.Size = new Size(234, 51);
      buttonAdd1.TabIndex = 11;
      buttonAdd1.Text = "добавить";
      buttonAdd1.UseVisualStyleBackColor = false;
      buttonAdd1.Click += buttonAdd1_Click;
      // 
      // buttonExit
      // 
      buttonExit.BackColor = Color.Silver;
      buttonExit.FlatAppearance.BorderColor = Color.FromArgb(64, 0, 64);
      buttonExit.FlatAppearance.BorderSize = 5;
      buttonExit.Font = new Font("Consolas", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
      buttonExit.ForeColor = Color.FromArgb(64, 0, 64);
      buttonExit.Location = new Point(286, 451);
      buttonExit.Margin = new Padding(3, 4, 3, 4);
      buttonExit.Name = "buttonExit";
      buttonExit.Size = new Size(234, 51);
      buttonExit.TabIndex = 12;
      buttonExit.Text = "отмена";
      buttonExit.UseVisualStyleBackColor = false;
      buttonExit.Click += buttonExit_Click;
      // 
      // FormAdd
      // 
      AutoScaleDimensions = new SizeF(10F, 25F);
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size(557, 562);
      Controls.Add(buttonExit);
      Controls.Add(buttonAdd1);
      Controls.Add(txtDistance);
      Controls.Add(txtWeight);
      Controls.Add(cmbType);
      Controls.Add(txtName);
      Controls.Add(label6);
      Controls.Add(label5);
      Controls.Add(label4);
      Controls.Add(label3);
      Controls.Add(label2);
      Controls.Add(label1);
      Margin = new Padding(3, 4, 3, 4);
      Name = "FormAdd";
      Text = "работа с объектом";
      ResumeLayout(false);
      PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.ComboBox cmbType;
    private System.Windows.Forms.TextBox txtWeight;
    private System.Windows.Forms.TextBox txtDistance;
    private System.Windows.Forms.Button buttonAdd1;
    private System.Windows.Forms.Button buttonExit;
  }
}