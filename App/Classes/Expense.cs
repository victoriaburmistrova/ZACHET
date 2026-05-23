using System;

namespace BudgetTracker
{
    public class Expense
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsMandatory { get; set; }

        public Expense()
        {
            Name = string.Empty;
            Category = "Остальное";
            Date = DateTime.Today;
        }
    }
}