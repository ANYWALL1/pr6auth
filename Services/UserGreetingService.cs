using System;

namespace ivaadg.Services
{
    public static class UserGreetingService
    {
        
        public static string GetTimeOfDayGreeting()
        {
            TimeSpan currentTime = DateTime.Now.TimeOfDay;
            TimeSpan morningStart = new TimeSpan(10, 0, 0);
            TimeSpan morningEnd = new TimeSpan(12, 0, 0);
            TimeSpan dayEnd = new TimeSpan(17, 0, 0);
            TimeSpan eveningEnd = new TimeSpan(19, 0, 0);

            if (currentTime >= morningStart && currentTime <= morningEnd)
            {
                return "Доброе утро";
            }
            else if (currentTime > morningEnd && currentTime <= dayEnd)
            {
                return "Добрый день";
            }
            else if (currentTime > dayEnd && currentTime <= eveningEnd)
            {
                return "Добрый вечер";
            }
            else
            {
                return "Здравствуйте";
            }
        }

        
        public static bool IsWorkingHours()
        {
            TimeSpan currentTime = DateTime.Now.TimeOfDay;
            TimeSpan workStart = new TimeSpan(10, 0, 0);
            TimeSpan workEnd = new TimeSpan(19, 0, 0);

            return currentTime >= workStart && currentTime <= workEnd;
        }

        
        public static string GetFullGreeting(string fullName)
        {
            string greeting = GetTimeOfDayGreeting();
            return $"{greeting}!\n{fullName}";
        }
    }
}
