using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using NLog;

namespace BudgetTracker
{
    public static class DataManager
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private static readonly string ExpensesFile = "expenses.json";

        public static List<Expense> LoadExpenses(out decimal monthlyBudget)
        {
            monthlyBudget = 0;

            if (!File.Exists(ExpensesFile))
            {
                Logger.Info("Файл с расходами не найден, создан новый список");
                return new List<Expense>();
            }

            try
            {
                string json = File.ReadAllText(ExpensesFile);
                dynamic data = JsonConvert.DeserializeObject(json);
                monthlyBudget = data?.MonthlyBudget ?? 0;
                var expenses = JsonConvert.DeserializeObject<List<Expense>>(data?.Expenses?.ToString() ?? "[]");
                Logger.Info($"Загружено {expenses.Count} записей, лимит {monthlyBudget:F2} руб.");
                return expenses;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Ошибка загрузки данных из файла");
                return new List<Expense>();
            }
        }

        public static void SaveExpenses(List<Expense> expenses, decimal monthlyBudget)
        {
            try
            {
                var data = new { MonthlyBudget = monthlyBudget, Expenses = expenses };
                string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(ExpensesFile, json);
                Logger.Debug($"Сохранено {expenses.Count} записей, лимит {monthlyBudget:F2} руб.");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Ошибка сохранения данных");
            }
        }
    }
}