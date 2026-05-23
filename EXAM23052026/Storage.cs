using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace EXAM23052026
{
    public class AppData
    {
        public List<Expense> Expenses { get; set; }
        public decimal Limit { get; set; }
    }

    public static class Storage
    {
        private static string file = "expenses.json";

        public static void Save(AppData data)
        {
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(file, json);
            Logger.Log("Сохранение/загрузка из файла");
        }

        public static AppData Load()
        {
            if (!File.Exists(file))
            {
                Logger.Log("Сохранение/загрузка из файла");
                return new AppData { Expenses = new List<Expense>(), Limit = 0 };
            }

            var json = File.ReadAllText(file);
            var data = JsonConvert.DeserializeObject<AppData>(json);
            Logger.Log("Сохранение/загрузка из файла");
            return data ?? new AppData { Expenses = new List<Expense>(), Limit = 0 };
        }
    }
}