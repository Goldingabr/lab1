// ========== Задание 1. Класс Date ==========
using System;

namespace DateTask
{
    public class Date
    {
        private uint year;
        private uint month;
        private uint day;

        public Date(uint year, uint month, uint day)
        {
            if (!IsValidDate(year, month, day))
                throw new ArgumentException("Некорректная дата!");
            this.year = year;
            this.month = month;
            this.day = day;
        }

        ~Date()
        {
            Console.WriteLine($"[Деструктор] Объект Date {this} уничтожен");
        }

        public uint Year
        {
            get => year;
            set
            {
                if (!IsValidDate(value, month, day))
                    throw new ArgumentException("Некорректный год");
                year = value;
            }
        }

        public uint Month
        {
            get => month;
            set
            {
                if (!IsValidDate(year, value, day))
                    throw new ArgumentException("Некорректный месяц");
                month = value;
            }
        }

        public uint Day
        {
            get => day;
            set
            {
                if (!IsValidDate(year, month, value))
                    throw new ArgumentException("Некорректный день");
                day = value;
            }
        }

        private bool IsValidDate(uint y, uint m, uint d)
        {
            if (m < 1 || m > 12) return false;
            if (d < 1 || d > DaysInMonth(y, m)) return false;
            return true;
        }

        private static uint DaysInMonth(uint year, uint month)
        {
            return month switch
            {
                2 => IsLeapYear(year) ? 29u : 28u,
                4 or 6 or 9 or 11 => 30u,
                _ => 31u
            };
        }

        public static bool IsLeapYear(uint year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }

        public bool IsLeapYear() => IsLeapYear(year);

        public Date AddDays(uint days)
        {
            uint y = year, m = month, d = day + days;
            while (d > DaysInMonth(y, m))
            {
                d -= DaysInMonth(y, m);
                m++;
                if (m > 12)
                {
                    m = 1;
                    y++;
                }
            }
            return new Date(y, m, d);
        }

        public Date SubtractDays(uint days)
        {
            uint y = year, m = month, d = day;
            long diff = (long)d - days;
            while (diff <= 0)
            {
                if (m == 1)
                {
                    m = 12;
                    y--;
                }
                else
                    m--;
                diff += DaysInMonth(y, m);
            }
            return new Date(y, m, (uint)diff);
        }

        public uint DaysBetween(Date other)
        {
            if (other is null) throw new ArgumentNullException(nameof(other));
            Date start = this < other ? this : other;
            Date end = this < other ? other : this;
            uint count = 0;
            while (start < end)
            {
                start = start.AddDays(1);
                count++;
            }
            return count;
        }

        public static bool operator ==(Date d1, Date d2)
        {
            if (ReferenceEquals(d1, d2)) return true;
            if (d1 is null || d2 is null) return false;
            return d1.year == d2.year && d1.month == d2.month && d1.day == d2.day;
        }

        public static bool operator !=(Date d1, Date d2) => !(d1 == d2);

        public static bool operator <(Date d1, Date d2)
        {
            if (d1 is null || d2 is null) return false;
            if (d1.year != d2.year) return d1.year < d2.year;
            if (d1.month != d2.month) return d1.month < d2.month;
            return d1.day < d2.day;
        }

        public static bool operator >(Date d1, Date d2) => d2 < d1;
        public static bool operator <=(Date d1, Date d2) => !(d1 > d2);
        public static bool operator >=(Date d1, Date d2) => !(d1 < d2);

        public override bool Equals(object obj) => obj is Date d && this == d;
        public override int GetHashCode() => HashCode.Combine(year, month, day);
        public override string ToString() => $"{year}.{month:D2}.{day:D2}";
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Задание 1. Класс Date ===\n");
            try
            {
                Console.Write("Введите год: ");
                uint y = uint.Parse(Console.ReadLine());
                Console.Write("Введите месяц: ");
                uint m = uint.Parse(Console.ReadLine());
                Console.Write("Введите день: ");
                uint d = uint.Parse(Console.ReadLine());
                Date date = new Date(y, m, d);
                Console.WriteLine($"Исходная дата: {date}");

                Console.Write("Введите количество дней для прибавления: ");
                uint add = uint.Parse(Console.ReadLine());
                Date newDate = date.AddDays(add);
                Console.WriteLine($"Дата + {add} дней = {newDate}");

                Console.Write("Введите количество дней для вычитания: ");
                uint sub = uint.Parse(Console.ReadLine());
                Date prevDate = date.SubtractDays(sub);
                Console.WriteLine($"Дата - {sub} дней = {prevDate}");

                Console.WriteLine($"Год {date.Year} високосный? {date.IsLeapYear()}");

                Console.WriteLine("\nВведите вторую дату для сравнения:");
                Console.Write("Год: ");
                uint y2 = uint.Parse(Console.ReadLine());
                Console.Write("Месяц: ");
                uint m2 = uint.Parse(Console.ReadLine());
                Console.Write("День: ");
                uint d2 = uint.Parse(Console.ReadLine());
                Date other = new Date(y2, m2, d2);
                Console.WriteLine($"Вторая дата: {other}");
                Console.WriteLine($"Дней между датами: {date.DaysBetween(other)}");
                Console.WriteLine($"{date} < {other} ? {date < other}");
                Console.WriteLine($"{date} == {other} ? {date == other}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}