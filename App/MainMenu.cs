using BudgetTracker;
using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App
{
    public partial class MainMenu : Form
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        private List<Expense> expenses;
        private decimal monthlyBudget;
        private Timer autoSaveTimer;
        public MainMenu()
        {
            InitializeComponent();
            Logger.Info("═══════════════════════════════════════════════════════════");
            Logger.Info("ПРИЛОЖЕНИЕ ЗАПУЩЕНО");

            LoadData();
            UpdateBudgetUI();
            ApplyFilter();
            SetupAutoSave();
        }
        private void SetupAutoSave()
        {
            autoSaveTimer = new Timer();
            autoSaveTimer.Interval = 30000;
            autoSaveTimer.Tick += new EventHandler(AutoSaveTimer_Tick);
            autoSaveTimer.Start();
            Logger.Info("Автосохранение настроено (интервал 30 сек)");
        }
        private void AutoSaveTimer_Tick(object sender, EventArgs e)
        {
            SaveData();
            Logger.Debug("Автосохранение данных");
        }
        private void ApplyFilter()
        {
            if (cboCategoryFilter.SelectedItem == null)
            {
                return;
            }

            string category = cboCategoryFilter.SelectedItem.ToString();
            DateTime selectedMonth = dtpMonth.Value;

            List<Expense> filtered = new List<Expense>();

            for (int i = 0; i < expenses.Count; i++)
            {
                Expense exp = expenses[i];

                bool categoryMatch = false;
                if (category == "Все")
                {
                    categoryMatch = true;
                }
                else if (exp.Category == category)
                {
                    categoryMatch = true;
                }

                bool dateMatch = (exp.Date.Year == selectedMonth.Year && exp.Date.Month == selectedMonth.Month);

                if (categoryMatch && dateMatch)
                {
                    filtered.Add(exp);
                }
            }

            dgvExpenses.DataSource = null;
            dgvExpenses.DataSource = filtered;
            SetupDataGridViewColumns();
            UpdateBudgetUI();
        }
        private void SetupDataGridViewColumns()
        {
            if (dgvExpenses.Columns.Count > 0)
            {
                if (dgvExpenses.Columns[0].DataPropertyName != "Name")
                {
                    dgvExpenses.Columns["Name"].DataPropertyName = "Name";
                    dgvExpenses.Columns["Amount"].DataPropertyName = "Amount";
                    dgvExpenses.Columns["Category"].DataPropertyName = "Category";
                    dgvExpenses.Columns["Date"].DataPropertyName = "Date";
                    dgvExpenses.Columns["IsMandatory"].DataPropertyName = "IsMandatory";

                    dgvExpenses.Columns["Amount"].DefaultCellStyle.Format = "N2";
                    dgvExpenses.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvExpenses.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                }
            }
        }
        private void UpdateBudgetUI()
        {
            DateTime selectedMonth = dtpMonth.Value;
            decimal spent = 0;

            for (int i = 0; i < expenses.Count; i++)
            {
                Expense exp = expenses[i];
                if (exp.Date.Year == selectedMonth.Year && exp.Date.Month == selectedMonth.Month)
                {
                    spent = spent + exp.Amount;
                }
            }

            decimal remaining = monthlyBudget - spent;
            int percent = 0;

            if (monthlyBudget > 0)
            {
                percent = (int)((spent / monthlyBudget) * 100);
                if (percent > 100) percent = 100;
            }

            progressBar.Value = percent;
            lblRemaining.Text = "Остаток: " + remaining.ToString("N2") + " руб. | Потрачено: " + spent.ToString("N2") + " руб. | " + percent.ToString() + "% от лимита";

            if (spent > monthlyBudget && monthlyBudget > 0)
            {
                decimal overrun = spent - monthlyBudget;
                statusLabel.Text = "ПРЕВЫШЕНИЕ БЮДЖЕТА! Превышение: " + overrun.ToString("N2") + " руб.";
                statusStrip.BackColor = System.Drawing.Color.Red;
                Logger.Warn("Превышение бюджета! Месяц=" + selectedMonth.ToString("MMMM yyyy") + ", Лимит=" + monthlyBudget.ToString("N2") + " руб., Потрачено=" + spent.ToString("N2") + " руб., Превышение=" + overrun.ToString("N2") + " руб.");
            }
            else
            {
                statusLabel.Text = "Бюджет в норме";
                statusStrip.BackColor = System.Drawing.Color.Empty;
            }
        }


        private void statusStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void LoadData()
        {
            expenses = DataManager.LoadExpenses(out monthlyBudget);
            nudBudget.Value = monthlyBudget;
        }
        private void SaveData()
        {
            DataManager.SaveExpenses(expenses, monthlyBudget);
        }
        private void MainMenu_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditExpenseForm form = new AddEditExpenseForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                expenses.Add(form.ResultExpense);
                SaveData();
                ApplyFilter();
                Logger.Info("Добавлен расход: " + form.ResultExpense.Name + ", " + form.ResultExpense.Amount.ToString("F2") + " руб., " + form.ResultExpense.Category);
                MessageBox.Show("Расход '" + form.ResultExpense.Name + "' успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            form.Dispose();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите расход для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Expense selected = (Expense)dgvExpenses.CurrentRow.DataBoundItem;
            DialogResult result = MessageBox.Show("Вы действительно хотите удалить расход '" + selected.Name + "' на сумму " + selected.Amount.ToString("N2") + " руб.?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Logger.Warn("Удален расход: " + selected.Name + ", " + selected.Amount.ToString("F2") + " руб., " + selected.Category);
                expenses.Remove(selected);
                SaveData();
                ApplyFilter();
                MessageBox.Show("Расход удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        
        }

        private void btnClearMonth_Click(object sender, EventArgs e)
        {
            DateTime selectedMonth = dtpMonth.Value;
            int count = 0;

            for (int i = 0; i < expenses.Count; i++)
            {
                Expense exp = expenses[i];
                if (exp.Date.Year == selectedMonth.Year && exp.Date.Month == selectedMonth.Month)
                {
                    count = count + 1;
                }
            }

            if (count == 0)
            {
                MessageBox.Show("За выбранный месяц нет расходов", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Очистить все " + count.ToString() + " трат за " + selectedMonth.ToString("MMMM yyyy") + "?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                List<Expense> newExpenses = new List<Expense>();
                for (int i = 0; i < expenses.Count; i++)
                {
                    Expense exp = expenses[i];
                    if (!(exp.Date.Year == selectedMonth.Year && exp.Date.Month == selectedMonth.Month))
                    {
                        newExpenses.Add(exp);
                    }
                }
                expenses = newExpenses;
                SaveData();
                ApplyFilter();
                Logger.Warn("Очищены все траты за " + selectedMonth.ToString("MMMM yyyy"));
                MessageBox.Show("Траты за месяц очищены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void nudBudget_ValueChanged(object sender, EventArgs e)
        {
            decimal oldBudget = monthlyBudget;
            monthlyBudget = nudBudget.Value;
            SaveData();
            UpdateBudgetUI();
            Logger.Info("Изменение лимита бюджета: " + oldBudget.ToString("F2") + " → " + monthlyBudget.ToString("F2") + " руб.");
        }
        private void btnShowStats_Click(object sender, EventArgs e)
        {

        }

        private void dtpMonth_ValueChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void cboCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            autoSaveTimer.Stop();
            SaveData();
            Logger.Info("Приложение закрыто");
            Logger.Info("═══════════════════════════════════════════════════════════");
            base.OnFormClosing(e);
        }
    }
}
