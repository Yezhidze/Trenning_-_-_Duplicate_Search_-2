using System;
using System.Collections.Generic;

Console.Write("Введите количество элементов: ");
var size = Convert.ToInt32(Console.ReadLine());

var array = new int[size];
RandomFill(array, 0, 20);

PrintArray(array);

var current = FirstDuplicate(array);
Console.WriteLine(current == int.MinValue ? "Повторяющегося элемента не найдено!" : current.ToString());

return;

void RandomFill(int[] arr, int begin, int end)
{
    var random = new Random();
    for (int i = 0; i < arr.Length; i++)
    {
        arr[i] = random.Next(begin, end + 1);
    }
}

int FirstDuplicate(int[] arr)
{
    var current = int.MinValue;
    // или не current, а firstDuplicate (Первый дубликат) - чтобы сразу было ясно.
    HashSet<int> tmp = new HashSet<int>();
    foreach (int i in arr)
    {
        if (!tmp.Contains(i))
            tmp.Add(i);
        else
        {
            current = i;
            break;
        }
        // или можно короче:
        /*if (!tmp.Add(i))
        * {
        *     current = i;
              break;
        * }
            */
    }
    return current;
}

void PrintArray(int[] array)
{
    var str = string.Join(", ", array);
    Console.WriteLine($" {{ {str} }} ");
}