using System.Diagnostics;

const int size = 50_000_000;
const int accesses = 50_000_000;

int[] data = new int[size];
for (int i = 0; i < data.Length; i++)
{
    data[i] = i;
}

long sumSeq = 0;
Stopwatch swSeq = Stopwatch.StartNew();
for (int i = 0; i < data.Length; i++)
{
    sumSeq += data[i];
}
swSeq.Stop();
Console.WriteLine($"Последовательно: {swSeq.ElapsedMilliseconds} мс (Сумма: {sumSeq})");

foreach (int step in new[] { 1, 2, 4, 8, 16, 32, 64 })
{
    RunTest($"Шаг {step}", data, step, accesses);
}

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
            index %= data.Length;
        }
    }
    timer.Stop();
    Console.WriteLine($"{name}: {timer.ElapsedMilliseconds} мс");
    Console.WriteLine($"Сумма: {sum}");
}
