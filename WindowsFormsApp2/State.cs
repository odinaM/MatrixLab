using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    public static class State
    {
        public static string Name = "";   // Имя
        public static string Group = "";  // Группа
        public static int Score = 0;      // Счетчик баллов

        // Массивы для итоговой таблицы
        public static string[] Questions = new string[20]; // Тексты вопросов
        public static string[] Results = new string[20];   // "Верно" или "Ошибка"
    }
}
