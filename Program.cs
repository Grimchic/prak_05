// using System.Diagnostics;
// const int size = 50_000_000;
//  int[] data = new int[size];
// for (int i = 0; i < data.Length; i++)
// {
//     data[i] = i;
// }
// long sum = 0;
// Stopwatch timer = Stopwatch.StartNew();
// for (int i = 0; i < data.Length; i+= 16)
// {
//     sum += data[i];
// }
// timer.Stop();
// System.Console.WriteLine($"Результат: {sum}");
// System.Console.WriteLine($"Время: {timer.ElapsedMilliseconds} мс");

// using System.Diagnostics;
// const int size = 50_000_000;
// const int repetitions = 5;
// int[] data = new int[size];
// for (int i = 0; i < data.Length; i++)
// {
//     data[i] = i;
// }
// long sum = 0;
// Stopwatch timer = Stopwatch.StartNew();
// for (int r = 0; r < repetitions; r++)
// {
//     for (int i = 0; i < data.Length; i += 16)
//     {
//         sum += data[i];
//     }
// }
// timer.Stop();
// System.Console.WriteLine("Последовательный доступ");
// System.Console.WriteLine($"Результат: {sum}");
// System.Console.WriteLine($"Время: {timer.ElapsedMilliseconds} мс");

using System.Diagnostics;

const int size = 50_000_000;
const int accesses = 50_000_000;
int[] data = new int[size];
for (int i = 0; i < data.Length; i++)
{
    data[i] = i;
}
RunTest("Шаг 16", data, 16, accesses);
static void RunTest(string name, int[] data, int step, int accesses)
{
    long sum = 0;
    Stopwatch timer = Stopwatch.StartNew();
    int index = 0;
    for (int i = 0; i < accesses; i++)
    {
        sum += data[index];
        index += step;
        if (index >= data.Length)
        {
            index -= data.Length;
        }
    }
    timer.Stop();
    System.Console.WriteLine($"{name}: {timer.ElapsedMilliseconds} мс");
    System.Console.WriteLine($"Сумма: {sum} ");
    System.Console.WriteLine();
}