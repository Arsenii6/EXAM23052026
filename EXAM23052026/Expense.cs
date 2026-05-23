using System;

namespace EXAM23052026
{
    public class Expense
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsRequired { get; set; }
    }
}