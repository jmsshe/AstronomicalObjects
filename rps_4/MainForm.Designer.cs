namespace _4rps
{
  partial class MainForm
  {
    /// <summary>
    /// Обязательная переменная конструктора.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Освободить все используемые ресурсы.
    /// </summary>
    /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    /// <summary>
    /// Требуемый метод для поддержки конструктора — не изменяйте 
    /// содержимое этого метода с помощью редактора кода.
    /// </summary>
    private void InitializeComponent()
    {
      components = new System.ComponentModel.Container();
      DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
      DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
      label1 = new Label();
      dataGridView = new DataGridView();
      buttonAdd = new Button();
      buttonEdit = new Button();
      buttonSave = new Button();
      menuStrip1 = new MenuStrip();
      MenuGreeting = new ToolStripMenuItem();
      checkerGreeting = new ToolStripMenuItem();
      contextMenuStrip1 = new ContextMenuStrip(components);
      colorDialog1 = new ColorDialog();
      ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
      menuStrip1.SuspendLayout();
      SuspendLayout();
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Font = new Font("Consolas", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
      label1.ForeColor = Color.FromArgb(64, 0, 64);
      label1.Location = new Point(38, 84);
      label1.Name = "label1";
      label1.Size = new Size(555, 33);
      label1.TabIndex = 0;
      label1.Text = "Естественные астрономические объекты";
      // 
      // dataGridView
      // 
      dataGridViewCellStyle5.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
      dataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
      dataGridView.BackgroundColor = SystemColors.ButtonHighlight;
      dataGridView.BorderStyle = BorderStyle.Fixed3D;
      dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
      dataGridViewCellStyle6.BackColor = SystemColors.Control;
      dataGridViewCellStyle6.Font = new Font("Consolas", 8F, FontStyle.Bold, GraphicsUnit.Point, 204);
      dataGridViewCellStyle6.ForeColor = Color.FromArgb(64, 0, 64);
      dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
      dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
      dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
      dataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
      dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      dataGridView.Location = new Point(44, 156);
      dataGridView.Margin = new Padding(3, 4, 3, 4);
      dataGridView.Name = "dataGridView";
      dataGridView.RowHeadersWidth = 62;
      dataGridView.RowTemplate.Height = 28;
      dataGridView.Size = new Size(807, 263);
      dataGridView.TabIndex = 1;
      // 
      // buttonAdd
      // 
      buttonAdd.BackColor = Color.Silver;
      buttonAdd.FlatAppearance.BorderColor = Color.FromArgb(64, 0, 64);
      buttonAdd.FlatAppearance.BorderSize = 5;
      buttonAdd.Font = new Font("Consolas", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
      buttonAdd.ForeColor = Color.FromArgb(64, 0, 64);
      buttonAdd.Location = new Point(44, 464);
      buttonAdd.Margin = new Padding(3, 4, 3, 4);
      buttonAdd.Name = "buttonAdd";
      buttonAdd.Size = new Size(238, 51);
      buttonAdd.TabIndex = 2;
      buttonAdd.Text = "добавить объект";
      buttonAdd.UseVisualStyleBackColor = false;
      buttonAdd.Click += buttonAdd_Click;
      // 
      // buttonEdit
      // 
      buttonEdit.BackColor = Color.Silver;
      buttonEdit.FlatAppearance.BorderColor = Color.FromArgb(64, 0, 64);
      buttonEdit.FlatAppearance.BorderSize = 5;
      buttonEdit.Font = new Font("Consolas", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
      buttonEdit.ForeColor = Color.FromArgb(64, 0, 64);
      buttonEdit.Location = new Point(311, 464);
      buttonEdit.Margin = new Padding(3, 4, 3, 4);
      buttonEdit.Name = "buttonEdit";
      buttonEdit.Size = new Size(282, 51);
      buttonEdit.TabIndex = 3;
      buttonEdit.Text = "редактировать данные";
      buttonEdit.UseVisualStyleBackColor = false;
      buttonEdit.Click += button1_Click;
      // 
      // buttonSave
      // 
      buttonSave.BackColor = Color.Silver;
      buttonSave.FlatAppearance.BorderColor = Color.FromArgb(64, 0, 64);
      buttonSave.FlatAppearance.BorderSize = 5;
      buttonSave.Font = new Font("Consolas", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
      buttonSave.ForeColor = Color.FromArgb(64, 0, 64);
      buttonSave.Location = new Point(617, 464);
      buttonSave.Margin = new Padding(3, 4, 3, 4);
      buttonSave.Name = "buttonSave";
      buttonSave.Size = new Size(234, 51);
      buttonSave.TabIndex = 4;
      buttonSave.Text = "сохранить список";
      buttonSave.UseVisualStyleBackColor = false;
      buttonSave.Click += button2_Click;
      // 
      // menuStrip1
      // 
      menuStrip1.ImageScalingSize = new Size(20, 20);
      menuStrip1.Items.AddRange(new ToolStripItem[] { MenuGreeting });
      menuStrip1.Location = new Point(0, 0);
      menuStrip1.Name = "menuStrip1";
      menuStrip1.Padding = new Padding(8, 2, 0, 2);
      menuStrip1.Size = new Size(928, 33);
      menuStrip1.TabIndex = 28;
      menuStrip1.Text = "menuStrip1";
      // 
      // MenuGreeting
      // 
      MenuGreeting.DropDownItems.AddRange(new ToolStripItem[] { checkerGreeting });
      MenuGreeting.Name = "MenuGreeting";
      MenuGreeting.Size = new Size(156, 29);
      MenuGreeting.Text = "Дополнительно";
      // 
      // checkerGreeting
      // 
      checkerGreeting.Checked = true;
      checkerGreeting.CheckOnClick = true;
      checkerGreeting.CheckState = CheckState.Indeterminate;
      checkerGreeting.Name = "checkerGreeting";
      checkerGreeting.Size = new Size(274, 34);
      checkerGreeting.Text = "Вывод приветствия";
      checkerGreeting.Click += CheckerGreeting_Click;
      // 
      // contextMenuStrip1
      // 
      contextMenuStrip1.ImageScalingSize = new Size(24, 24);
      contextMenuStrip1.Name = "contextMenuStrip1";
      contextMenuStrip1.Size = new Size(61, 4);
      // 
      // MainForm
      // 
      AutoScaleDimensions = new SizeF(10F, 25F);
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size(928, 562);
      Controls.Add(menuStrip1);
      Controls.Add(buttonSave);
      Controls.Add(buttonEdit);
      Controls.Add(buttonAdd);
      Controls.Add(dataGridView);
      Controls.Add(label1);
      Margin = new Padding(3, 4, 3, 4);
      Name = "MainForm";
      Text = "работа 4";
      Load += MainForm_Load;
      ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
      menuStrip1.ResumeLayout(false);
      menuStrip1.PerformLayout();
      ResumeLayout(false);
      PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.DataGridView dataGridView;
    private System.Windows.Forms.Button buttonAdd;
    private System.Windows.Forms.Button buttonEdit;
    private System.Windows.Forms.Button buttonSave;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem MenuGreeting;
    private System.Windows.Forms.ToolStripMenuItem checkerGreeting;
    private ContextMenuStrip contextMenuStrip1;
    private ColorDialog colorDialog1;
  }
}

