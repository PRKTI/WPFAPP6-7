using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFAPP6.Models;

namespace WPFAPP6.Services
{
    public static class ScheduleHelper
    {
        public static readonly TimeSpan WorkStart = new TimeSpan(10, 0, 0);
        public static readonly TimeSpan WorkEnd = new TimeSpan(19, 0, 0);
        public static readonly TimeSpan AutoLogoutTime = new TimeSpan(19, 0, 1);

        private static readonly TimeSpan MorningEnd = new TimeSpan(12, 0, 59);
        private static readonly TimeSpan DayEnd = new TimeSpan(17, 0, 59);

        public const string AccessDeniedMessage = "Доступ запрещен. Рабочее время системы: с 10:00 до 19:00";
        public const string OutOfHoursReason = "Попытка входа в нерабочее время";
        public const string ShiftEndedMessage = "Рабочий день окончен. Сеанс завершен";

        public static bool IsWithinWorkingHours(TimeSpan timeOfDay)
        {
            return timeOfDay >= WorkStart && timeOfDay <= WorkEnd;
        }

        public static bool IsShiftExpired(TimeSpan timeOfDay)
        {
            return timeOfDay >= AutoLogoutTime;
        }

        public static string GetGreetingPrefix(TimeSpan timeOfDay)
        {
            if (timeOfDay <= MorningEnd)
            {
                return "Доброе утро";
            }

            if (timeOfDay <= DayEnd)
            {
                return "Добрый день";
            }

            return "Добрый вечер";
        }

        public static string FormatFio(users user)
        {
            if (user == null)
            {
                return "Гость";
            }

            string rawFio = user.persons != null ? user.persons.full_name : user.login;
            if (string.IsNullOrWhiteSpace(rawFio))
            {
                return user.login;
            }

            string[] parts = rawFio.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
        }

        public static TimeSpan GetTimeToShiftEnd(TimeSpan timeOfDay)
        {
            TimeSpan remaining = WorkEnd - timeOfDay;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }
    }
}
