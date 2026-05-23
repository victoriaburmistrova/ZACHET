using System;
using System.Windows.Forms;
using NLog;

namespace BudgetTracker
{
    public partial class AddEditExpenseForm : Form
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        public Expense ResultExpense { get; private set; }
        private Expense editingExpense;
        private bool isEditMode;

        public AddEditExpenseForm(Expense expenseToEdit = null)
        {
            InitializeComponent();

            if (expenseToEdit != null)
            {
                isEditMode = true;
                editingExpense = expenseToEdit;
                this.Text = "Редактировать расход";

                txtName.Text = expenseToEdit.Name;
                numAmount.Value = expenseToEdit.Amount;

                for (int i = 0; i < cboCategory.Items.Count; i++)
                {
                    if (cboCategory.Items[i].ToString() == expenseToEdit.Category)
                    {
                        cboCategory.SelectedIndex = i;
                        break;
                    }
                }

                dtpDate.Value = expenseToEdit.Date;
                chkMandatory.Checked = expenseToEdit.IsMandatory;
            }
            else
            {
                isEditMode = false;
                this.Text = "Добавить расход";
                cboCategory.SelectedIndex = 4;
                dtpDate.Value = DateTime.Today;
            }
        }

        

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                Logger.Warn("Попытка сохранения с пустым названием траты");
                MessageBox.Show("Название траты не может быть пустым!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numAmount.Value <= 0)
            {
                Logger.Warn("Попытка сохранения с суммой " + numAmount.Value.ToString("F2") + " руб. (<=0)");
                MessageBox.Show("Сумма должна быть больше 0!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultExpense = new Expense();
            ResultExpense.Name = txtName.Text.Trim();
            ResultExpense.Amount = numAmount.Value;
            ResultExpense.Category = cboCategory.SelectedItem.ToString();
            ResultExpense.Date = dtpDate.Value.Date;
            ResultExpense.IsMandatory = chkMandatory.Checked;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private TextBox txtName;
        private NumericUpDown numAmount;
        private ComboBox cboCategory;
        private DateTimePicker dtpDate;
        private CheckBox chkMandatory;
        private Button btnSave;
        private Button btnCancel;
        private Label lblName, lblAmount, lblCategory, lblDate;
    }
}