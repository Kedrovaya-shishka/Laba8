// Лабораторная работа №8
// Дата и время
// Базовый уровень, 24
//1
Console.Write("Введите время сигнала в формате hh:mm:ss.fff: ");
string input = Console.ReadLine();
DateTime alarmTime = DateTime.ParseExact(input, "HH:mm:ss.fff", null);
int hours = alarmTime.Hour;
int minutes = alarmTime.Minute;
int seconds = alarmTime.Second;
int milliseconds = alarmTime.Millisecond;
Console.WriteLine($"Часы: {hours}");
Console.WriteLine($"Минуты: {minutes}");
Console.WriteLine($"Секунды: {seconds}");
Console.WriteLine($"Миллисекунды: {milliseconds}");
//2
DateTime now = DateTime.Now;
TimeSpan remaining = alarmTime - now;
if (remaining.TotalMilliseconds < 0)
{
    remaining = remaining.Add(new TimeSpan(1, 0, 0, 0));
}
Console.WriteLine($"Осталось минут до сигнала: {remaining.TotalMinutes:F2}");
int minutesFromStartOfDay = hours * 60 + minutes;
Console.WriteLine($"Сигнал произойдет на {minutesFromStartOfDay}-й минуте суток.");