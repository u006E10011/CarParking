using System;

namespace Project
{
    public static class Format
    {
        /// <summary>
        /// Форматирование времени
        /// </summary>
        /// <param name="time">Значение в секундах</param>
        /// <param name="format">
        /// <br>format по умолчанию равен false</br>
        /// <br>format = true: time = 120 => 2, time = 68 => 1:08</br>
        /// <br>format = false: time = 120 => 2:00, time = 68 => 1:08</br>
        /// </param>
        /// <returns>Возвращает отформатированное время</returns>
        public static string Time(float time, bool format = false)
        {
            TimeSpan span = TimeSpan.FromSeconds(time);
            string formattedTime = default;

            if (span.Hours == 0)
                formattedTime = Minutes(span, format);
            else
                formattedTime = Hour(span, format);

            return formattedTime;
        }


        private static string Minutes(TimeSpan time, bool format = false)
        {
            if (time.Minutes < 10)
            {
                if (time.Seconds == 0 && format)
                    return time.ToString(@"mm").Replace("0", string.Empty);
                else
                    return time.ToString(@"m\:ss");
            }
            else
            {
                if (time.Seconds == 0 && format)
                    return time.ToString(@"mm");
                else
                    return time.ToString(@"mm\:ss");
            }
        }

        private static string Hour(TimeSpan time, bool format = false)
        {
            if (time.Hours < 10)
            {
                if (time.Minutes == 0 && format)
                    return time.ToString(@"hh").Replace("0", string.Empty);
                else
                    return time.ToString(@"h\:mm");
            }
            else
            {
                if (time.Minutes == 0 && format)
                    return time.ToString(@"hh");
                else
                    return time.ToString(@"hh\:mm");
            }

        }
    }
}