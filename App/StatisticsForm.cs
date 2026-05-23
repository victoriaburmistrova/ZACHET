using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using NLog;

namespace BudgetTracker
{
    public partial class StatisticsForm : Form
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private Chart chartStats;
        private DataGridView dgvStats;

        public StatisticsForm(List<Expense> expenses, int year, int month)
        {
            InitializeComponent();

            List<Expense> monthExpenses = new List<Expense>();
            for (int i = 0; i < expenses.Count; i++)
            {
                Expense exp = expenses[i];
                if (exp.Date.Year == year && exp.Date.Month == month)
                {
                    monthExpenses.Add(exp);
                }
            }

            LoadStatistics(monthExpenses);
            Logger.Info("Открыта форма статистики за " + new DateTime(year, month, 1).ToString("MMMM yyyy"));
        }


        private void LoadStatistics(List<Expense> monthExpenses)
        {
            Dictionary<string, decimal> categoryTotals = new Dictionary<string, decimal>();

            for (int i = 0; i < monthExpenses.Count; i++)
            {
                Expense exp = monthExpenses[i];
                if (categoryTotals.ContainsKey(exp.Category))
                {
                    categoryTotals[exp.Category] = categoryTotals[exp.Category] + exp.Amount;
                }
                else
                {
                    categoryTotals[exp.Category] = exp.Amount;
                }
            }

            dgvStats.Columns.Clear();
            dgvStats.Columns.Add("Category", "Категория");
            dgvStats.Columns.Add("Total", "Сумма (руб.)");
            dgvStats.Columns["Total"].DefaultCellStyle.Format = "N2";
            dgvStats.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            if (categoryTotals.Count == 0)
            {
                dgvStats.Rows.Add("Нет данных за выбранный месяц", "0.00");
                chartStats.Visible = false;
                return;
            }

            chartStats.Visible = true;

            List<KeyValuePair<string, decimal>> sortedList = new List<KeyValuePair<string, decimal>>();
            foreach (KeyValuePair<string, decimal> pair in categoryTotals)
            {
                sortedList.Add(pair);
            }

            for (int i = 0; i < sortedList.Count - 1; i++)
            {
                for (int j = 0; j < sortedList.Count - 1 - i; j++)
                {
                    if (sortedList[j].Value < sortedList[j + 1].Value)
                    {
                        KeyValuePair<string, decimal> temp = sortedList[j];
                        sortedList[j] = sortedList[j + 1];
                        sortedList[j + 1] = temp;
                    }
                }
            }

            decimal total = 0;
            for (int i = 0; i < sortedList.Count; i++)
            {
                total = total + sortedList[i].Value;
            }

            for (int i = 0; i < sortedList.Count; i++)
            {
                dgvStats.Rows.Add(sortedList[i].Key, sortedList[i].Value);
            }

            chartStats.Series.Clear();
            Series series = new Series("Расходы");
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "{0} руб. ({1:#.#%})";

            for (int i = 0; i < sortedList.Count; i++)
            {
                double percentage = 0;
                if (total > 0)
                {
                    percentage = (double)(sortedList[i].Value / total);
                }

                series.Points.AddXY(sortedList[i].Key, sortedList[i].Value);
                int pointIndex = series.Points.Count - 1;
                series.Points[pointIndex].Label = sortedList[i].Key + "\n" + sortedList[i].Value.ToString("N0") + " руб.\n(" + percentage.ToString("P1") + ")";
            }

            chartStats.Series.Add(series);

            chartStats.Titles.Clear();
            Title title = new Title();
            title.Text = "Расходы за " + DateTime.Now.ToString("MMMM yyyy") + "\nОбщая сумма: " + total.ToString("N2") + " руб.";
            title.Docking = Docking.Top;
            title.Font = new System.Drawing.Font("Microsoft Sans Serif", 10, System.Drawing.FontStyle.Bold);
            chartStats.Titles.Add(title);

            chartStats.Legends.Clear();
            Legend legend = new Legend();
            legend.Docking = Docking.Right;
            chartStats.Legends.Add(legend);
        }

        private void chartStats_Click(object sender, EventArgs e)
        {

        }

        private void StatisticsForm_Load(object sender, EventArgs e)
        {

        }
    }
}