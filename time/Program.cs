Console.Write("Введите первое время (чч:мм:сс): ");
TimeOnly t1 = TimeOnly.Parse(Console.ReadLine());
Console.Write("Введите второе время (чч:мм:сс): ");
TimeOnly t2 = TimeOnly.Parse(Console.ReadLine());
TimeSpan diff = t2.ToTimeSpan() - t1.ToTimeSpan();
if (diff < TimeSpan.Zero)
    diff = diff.Negate();
double hours = diff.TotalHours;
Console.WriteLine($"Количество часов между моментами: {hours}");