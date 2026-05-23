using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace EXAM23052026
{
    public partial class MainForm : Form
    {
        private AppData data;
        private decimal oldLimit;
        public MainForm()
        {
            InitializeComponent();
            Logger.Log("Запуск и закрытие приложения");

            data = Storage.Load();
            oldLimit = data.Limit;
            comboFilter.Items.Add("Все");
            comboFilter.Items.AddRange(new string[] { "Еда", "Транспорт", "Развлечения", "Здоровье", "Остальное" });
            comboFilter.SelectedIndex = 0;
            numericLimit.Maximum = 1000000;
            numericLimit.Minimum = 0;
            numericLimit.DecimalPlaces = 2;
            numericLimit.Value = data.Limit;
            datePicker.Format = DateTimePickerFormat.Custom;
            datePicker.CustomFormat = "MMMM yyyy";
            datePicker.ShowUpDown = true;
            datePicker.Value = DateTime.Today;
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnClearMonth.Click += btnClearMonth_Click;
            datePicker.ValueChanged += (s, e) => UpdateAll();
            comboFilter.SelectedIndexChanged += (s, e) => UpdateGrid();
            numericLimit.ValueChanged += numericLimit_ValueChanged;
            UpdateAll();
        }

        private void numericLimit_ValueChanged(object sender, EventArgs e)
        {
            if (numericLimit.Value != oldLimit)
            {
                Logger.Log($"Изменение лимита бюджета: {oldLimit} → {numericLimit.Value}");
                oldLimit = numericLimit.Value;
            }
            UpdateBudget();
            SaveData();
        }
        private void UpdateAll()
        {
            UpdateGrid();
            UpdateBudget();
        }
        private void UpdateGrid()
        {
            var m = datePicker.Value.Month;
            var y = datePicker.Value.Year;

            var list = data.Expenses
                .Where(e => e.Date.Month == m && e.Date.Year == y);

            if (comboFilter.SelectedIndex > 0)
                list = list.Where(e => e.Category == comboFilter.Text);

            dataGridView1.DataSource = list.ToList();
        }
        private void UpdateBudget()
        {
            var m = datePicker.Value.Month;
            var y = datePicker.Value.Year;
            var sum = data.Expenses
                .Where(e => e.Date.Month == m && e.Date.Year == y)
                .Sum(e => e.Amount);
            var limit = numericLimit.Value;
            if (limit == 0)
                progressBar1.Value = 0;
            else
                progressBar1.Value = (int)Math.Min(100, sum / limit * 100);

            labelRemain.Text = $"Остаток: {(limit - sum):F2}";

            if (sum > limit && limit > 0)
            {
                this.BackColor = Color.Red;
                Logger.Log($"Превышение бюджета: {sum - limit}");
            }
            else
            {
                this.BackColor = SystemColors.Control;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new ExpenseForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                data.Expenses.Add(form.Expense);
                Logger.Log($"Добавление расхода: {form.Expense.Name}, {form.Expense.Amount}, {form.Expense.Category}");
                SaveAndUpdate();
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите расход!");
                return;
            }
            var oldExp = (Expense)dataGridView1.CurrentRow.DataBoundItem;
            var form = new ExpenseForm(oldExp);

            if (form.ShowDialog() == DialogResult.OK)
            {
                Logger.Log($"Редактирование: {oldExp.Name}, {oldExp.Amount}, {oldExp.Category} → {form.Expense.Name}, {form.Expense.Amount}, {form.Expense.Category}");
                SaveAndUpdate();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите расход!");
                return;
            }
            var exp = (Expense)dataGridView1.CurrentRow.DataBoundItem;

            if (MessageBox.Show($"Удалить {exp.Name}?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                data.Expenses.Remove(exp);
                Logger.Log($"Удаление расхода: {exp.Name}, {exp.Amount}, {exp.Category}");
                SaveAndUpdate();
            }
        }
        private void btnClearMonth_Click(object sender, EventArgs e)
        {
            var m = datePicker.Value.Month;
            var y = datePicker.Value.Year;
            var count = data.Expenses.Count(ex => ex.Date.Month == m && ex.Date.Year == y);

            if (count == 0)
            {
                MessageBox.Show("Нет расходов за месяц!");
                return;
            }

            if (MessageBox.Show($"Удалить все за {datePicker.Text}?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                data.Expenses.RemoveAll(ex => ex.Date.Month == m && ex.Date.Year == y);
                Logger.Log($"Очистка месяца: удалено {count} трат");
                SaveAndUpdate();
            }
        }
        private void SaveData()
        {
            data.Limit = numericLimit.Value;
            Storage.Save(data);
        }
        private void SaveAndUpdate()
        {
            SaveData();
            UpdateAll();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            SaveData();
            Logger.Log("Запуск и закрытие приложения");
        }
    }
}