using System;
using System.Windows.Forms;

namespace _4rps
{
  public partial class FormAdd : Form
  {
    public AstronomicalObject AstronomicalObject { get; private set; }
    public FormAdd()
    {
      InitializeComponent();
      AstronomicalObject = new AstronomicalObject();
      InitializeForm();
    }
    public FormAdd(AstronomicalObject obj) : this()
    {
      AstronomicalObject = obj;
      InitializeData();
    }
    private void InitializeForm()
    {
      cmbType.Items.AddRange(new[] { "Звезда", "Планета", "Галактика" });
    }
    private void InitializeData()
    {
      txtName.Text = AstronomicalObject.name;
      cmbType.SelectedItem = AstronomicalObject.type;
      txtWeight.Text = Convert.ToString(AstronomicalObject.weight);
      txtDistance.Text = Convert.ToString(AstronomicalObject.distanceFromEarth);
    }
    private void buttonAdd1_Click(object sender, EventArgs e)
    {
      //проверка ввода
      if (string.IsNullOrWhiteSpace(txtName.Text) ||
          string.IsNullOrWhiteSpace(cmbType.Text))
      {
        MessageBox.Show("Заполните все поля", "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      if (string.IsNullOrWhiteSpace(txtName.Text))
      {
        MessageBox.Show("Введите название объекта", "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      if (cmbType.SelectedItem == null)
      {
        MessageBox.Show("Выберите тип объекта", "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      if (!double.TryParse(txtWeight.Text, out double mass) || mass < 0)
      {
        MessageBox.Show("Введите корректную массу (число ≥ 0)", "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      if (!double.TryParse(txtDistance.Text, out double distance) || distance < 0)
      {
        MessageBox.Show("Введите корректное расстояние (число ≥ 0)", "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      DialogResult = DialogResult.OK;
      Close();
      AstronomicalObject.name = txtName.Text;
      AstronomicalObject.type = cmbType.SelectedItem.ToString();
      AstronomicalObject.weight = Convert.ToDouble(txtWeight.Text);
      AstronomicalObject.distanceFromEarth = Convert.ToDouble(txtDistance.Text);

      DialogResult = DialogResult.OK;
      Close();
    }
    private void buttonExit_Click(object sender, EventArgs e)
    {
      DialogResult = DialogResult.Cancel;
      Close();
    }

    private void label6_Click(object sender, EventArgs e)
    {

    }
  }
}