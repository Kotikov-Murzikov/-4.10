
Console.Write("Введите расстояние в километрах: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите расстояние в футах: ");
double b = Convert.ToDouble(Console.ReadLine());

double t;
t = b * 0.3048;
double z = Math.Round(t, 2);
double p;
p = z / 1000;
double j = Math.Round(p, 2);

if (a < j)
{
    Console.WriteLine($"Меньше растояние в километрах.");
}
else if (j < a)
{
    Console.WriteLine($"Меньше растояние в футах.");
}