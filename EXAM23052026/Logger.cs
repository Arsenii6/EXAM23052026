using System;
using System.IO;

namespace EXAM23052026
{
    public static class Logger
    {
        private static string path = "budget_log.txt";

        public static void Log(string msg)
        {
            File.AppendAllText(path, $"{DateTime.Now}: {msg}{Environment.NewLine}");
        }
    }
}