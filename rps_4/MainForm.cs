using System;
using System.Data;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;

namespace _4rps
{
  public partial class MainForm : Form
  {
    public AstronomicalObject AstronomicalObject { get; private set; }
    private AstronomyContext _context;
    private BindingSource _bindingSource;
    public MainForm()
    {
      _context = new AstronomyContext();
      _bindingSource = new BindingSource();
      AstronomicalObject = new AstronomicalObject();
      InitializeComponent(); //создает и настраивает элементы управления формы
      FormBorderStyle = FormBorderStyle.FixedSingle; //фиксированные границы окна
      MaximizeBox = false; //нельзя раскрывать окно
      InitializeDatabase();
      InitializeDataGridView();
      InitializeContextMenu();

      if (CheckingGreeting())
      {
        MessageBox.Show(Greeting(), "Приветствие",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        checkerGreeting.Checked = true;
      }
      else
      {
        checkerGreeting.Checked = false;
      }
    }
    private void InitializeDatabase()
    {
      _context = new AstronomyContext(); //создает новый экземпляр контекста базы данных
      _context.Database.EnsureCreated(); //инициализация БД
      _bindingSource = new BindingSource(); //создает новый экземпляр BindingSource для привязки данных с DataGridView
    }
    private void InitializeContextMenu()
    {
      var menu = new ContextMenuStrip(); //создает новый экземпляр контекстного меню

      var deleteItem = new ToolStripMenuItem("Удалить"); //создает пункт меню
      deleteItem.Click += (s, e) => DeleteSelectedRow();

      menu.Items.Add(deleteItem); //добавляет созданный пункт в контекстное меню
      dataGridView.ContextMenuStrip = menu; //привязывает контекстное меню к DataGridView
    }
    private void InitializeDataGridView()
    {
      dataGridView.AutoGenerateColumns = false; //отключает автоматическое создание столбцов
      dataGridView.AllowUserToAddRows = false; //Запрет на добавление новых строк через DataGridView
      dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect; //устанавливает режим выделения целых строк
      dataGridView.ReadOnly = true;
      //настройка столбцов
      dataGridView.Columns.Add(new DataGridViewTextBoxColumn
      {
        Name = "name",
        DataPropertyName = "name",
        HeaderText = "Название",
        Width = 150
      });

      dataGridView.Columns.Add(new DataGridViewTextBoxColumn
      {
        Name = "type",
        DataPropertyName = "type",
        HeaderText = "Тип объекта",
        Width = 100
      });
      DataGridViewComboBoxColumn typeColumn = new DataGridViewComboBoxColumn
      {
        Name = "type",
        HeaderText = "Тип объекта",
        DataPropertyName = "type",
        Width = 100,
        FlatStyle = FlatStyle.Flat,
        DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
      };
      /* typeColumn.Items.AddRange("Планета", "Звезда", "Галактика");
       if (dataGridView.Columns.Contains("type"))
         dataGridView.Columns.Remove("type");

       dataGridView.Columns.Add(typeColumn);*/

      dataGridView.Columns.Add(new DataGridViewTextBoxColumn
      {
        Name = "weight",
        DataPropertyName = "weight",
        HeaderText = "Масса",
        Width = 100
      });

      dataGridView.Columns.Add(new DataGridViewTextBoxColumn
      {
        Name = "distanceFromEarth",
        DataPropertyName = "distanceFromEarth",
        HeaderText = "Расстояние до Земли (св.г.)",
        Width = 150
      });

      /*      dataGridView.CellValidating += dataGridView_CellValidating; //проверка ввода перед завершением редактирования
            dataGridView.CellEndEdit += dataGridView_CellEndEdit; //завершение редактирования ячейки*/

      LoadData();
    }
    /*    private void dataGridView_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
          //проверка колонок с массой и расстоянием
          if (e.ColumnIndex == dataGridView.Columns["weight"].Index ||
              e.ColumnIndex == dataGridView.Columns["distanceFromEarth"].Index)
          {
            //string input = e.FormattedValue.ToString();
            string input = e.FormattedValue?.ToString() ?? string.Empty;
            //проверка на пустое значение
            if (string.IsNullOrWhiteSpace(input))
            {
              e.Cancel = true;
              dataGridView.Rows[e.RowIndex].ErrorText = "Поле не может быть пустым";
              return;
            }

            //проверка на число и положительное значение
            if (!double.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double value) || value < 0)
            {
              e.Cancel = true;
              dataGridView.Rows[e.RowIndex].ErrorText = "Введите положительное число";
              MessageBox.Show("Допустимы только положительные числа!",
                            "Ошибка ввода",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
            }
          }


        }
        private void dataGridView_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
          dataGridView.Rows[e.RowIndex].ErrorText = null;
          //очищает текст ошибки после успешного редактирования ячейки
        }*/
    private void LoadData()
    {
      _context.Objects.Load(); //загрузка данных из БД 
      _bindingSource.DataSource = _context.Objects.Local.ToBindingList(); //связывает BindingSource с контекстом
      dataGridView.DataSource = _bindingSource; //устанавливает BindingSource как источник данных для DataGridView
    }
    public static bool CheckingGreeting()
    {
      string filePath = Path.Combine(Application.StartupPath, "greeting.txt");
      if (!File.Exists(filePath))
      {
        File.WriteAllText(filePath, "true");
        return true;
      }

      string fileContent = File.ReadAllText(filePath);
      return bool.TryParse(fileContent, out bool result) && result;
    }

    public static string Greeting()
    {
      return "Практическая работа №4\r\n" +
             "Каталог астрономических объектов\r\n" +
             "Студент группы 434, Журавлева Александра Витальевна, вариант №6\r\n";
    }

    private void CheckerGreeting_Click(object sender, EventArgs e)
    {
      ChangeGreeting(this);
    }

    public static void ChangeGreeting(MainForm boxCheck)
    {
      File.WriteAllText(Path.Combine(Application.StartupPath, "greeting.txt"),
          boxCheck.checkerGreeting.Checked.ToString());
    }

    private void buttonAdd_Click(object sender, EventArgs e)
    {
      var formAdd = new FormAdd();
      if (formAdd.ShowDialog() == DialogResult.OK)
      {
        _context.Objects.Add(formAdd.AstronomicalObject); //добавление нового астрономического объекта
        _context.SaveChanges();
        _bindingSource.ResetBindings(false); //обновляет привязку данных, чтобы изменения отобразились в DataGridView
      }
    }

    private void button1_Click(object sender, EventArgs e) //редактирование данных
    {
      if (dataGridView.SelectedRows.Count == 0) return; //проверяет, выбрана ли хотя бы одна строка в DataGridView

      var selectedObject = (AstronomicalObject)dataGridView.SelectedRows[0].DataBoundItem;
      //получает выделенный объект, DataBoundItem возвращает объект и приводит его к типу AstronomicalObject
      var formAdd = new FormAdd(selectedObject);

      if (formAdd.ShowDialog() == DialogResult.OK)
      {
        _context.SaveChanges();
        _bindingSource.ResetBindings(false); //обновляет привязку данных, чтобы изменения отобразились в DataGridView
      }
    }

    private void button2_Click(object sender, EventArgs e) //сохранение списка
    {
      using (var saveDialog = new SaveFileDialog())
      {
        saveDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
        saveDialog.DefaultExt = "txt";
        saveDialog.Title = "Сохранить каталог объектов";

        if (saveDialog.ShowDialog() == DialogResult.OK)
        {
          try
          {
            var data = _context.Objects.ToList();

            if (Path.GetExtension(saveDialog.FileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
            {
              StringBuilder sb = new StringBuilder();
              sb.AppendLine("Каталог астрономических объектов");
              sb.AppendLine(new string('-', 80));

              foreach (var obj in data)
              {
                sb.AppendLine($"Название: {obj.name}");
                sb.AppendLine($"Тип: {obj.type}");
                sb.AppendLine($"Масса: {obj.weight:N2} кг");
                sb.AppendLine($"Расстояние до Земли: {obj.distanceFromEarth:N2} св. лет");
                sb.AppendLine(new string('-', 80));
              }

              File.WriteAllText(saveDialog.FileName, sb.ToString());
            }
            MessageBox.Show($"Данные успешно сохранены в файл:\n{saveDialog.FileName}",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
          }
          catch (Exception ex)
          {
            MessageBox.Show($"Ошибка при сохранении файла:\n{ex.Message}",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
          }
        }
      }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
      _context?.Dispose();
      base.OnFormClosing(e);
    }

    private void DeleteSelectedRow()
    {
      //проверка на выделенные строки
      if (dataGridView.SelectedRows.Count == 0)
      {
        MessageBox.Show("Выберите строку для удаления",
                      "Информация",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Information);
        return;
      }

      //получаем выделенный объект
      var selectedRow = dataGridView.SelectedRows[0];
      var objToDelete = (AstronomicalObject)selectedRow.DataBoundItem;

      var result = MessageBox.Show($"Вы действительно хотите удалить объект '{objToDelete.name}'?",
                                 "Подтверждение удаления",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question);

      if (result == DialogResult.Yes)
      {
        try
        {
          _context.Objects.Remove(objToDelete);
          _context.SaveChanges();
          _bindingSource.Remove(objToDelete); //удаление из привязки данных

          MessageBox.Show("Объект успешно удален",
                        "Успех",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
          MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
        }
      }
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
  }
}