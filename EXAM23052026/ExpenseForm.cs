using System;
using System.Windows.Forms;

namespace EXAM23052026
{
    public partial class ExpenseForm : Form
    {
        public Expense Expense { get; private set; }
        public ExpenseForm(Expense exp = null)
        {
            InitializeComponent();
            comboBox1.Items.AddRange(new string[] { "Еда", "Транспорт", "Развлечения", "Здоровье", "Остальное" });
            comboBox1.SelectedIndex = 0;
            numericUpDown1.DecimalPlaces = 2;
            numericUpDown1.Maximum = 1000000;
            dateTimePicker1.Value = DateTime.Today;
            if (exp != null)
            {
                Expense = exp;
                textBox1.Text = exp.Name;
                numericUpDown1.Value = exp.Amount;
                comboBox1.Text = exp.Category;
                dateTimePicker1.Value = exp.Date;
                checkBox1.Checked = exp.IsRequired;
            }
            btnSave.Click += btnSave_Click;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите название!");
                return;
            }
            if (numericUpDown1.Value <= 0)
            {
                MessageBox.Show("Сумма должна быть больше 0!");
                return;
            }
            if (Expense == null)
                Expense = new Expense();
            Expense.Name = textBox1.Text;
            Expense.Amount = numericUpDown1.Value;
            Expense.Category = comboBox1.Text;
            Expense.Date = dateTimePicker1.Value;
            Expense.IsRequired = checkBox1.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}