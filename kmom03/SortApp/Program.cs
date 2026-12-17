using System;

static void PrintArray(int[] arr)
{
    foreach (var item in arr)
    {
        Console.Write(item + " ");
    }
    Console.WriteLine("\n");
}

int[] array = { 5, 2, 9, 1, 3 };
Console.WriteLine("Array before sorting:");
PrintArray(array);

Array.Sort(array);

Console.WriteLine("Array after sorting");
PrintArray(array);


static void PrintList(List<int> list)
{
    foreach (var item in list)
    {
        Console.Write(item + " ");
    }
    Console.WriteLine("\n");
}

List<int> list = new List<int> { 5, 2, 9, 1, 3};

Console.WriteLine("List before sorting");
PrintList(list);

list.Sort();

Console.WriteLine("List after sorting:");
PrintList(list);


static void PrintStringList(List<string> list)
{
    foreach (var item in list)
    {
        Console.Write(item + " ");

    }
    Console.WriteLine("\n");

}

List<string> names = new List<string> {  "Marie", "Andreas", "Betty" };

Console.WriteLine("List with names before sorting:");
PrintStringList(names);

names.Sort();
Console.WriteLine("List with names aftersorting:");
PrintStringList(names);



// Sortera tal i strängar

static void PrintStringList1(List<string> list)
{
    foreach (var item in list)
    {
        Console.Write(item + " ");

    }
    Console.WriteLine("\n");

}
static int GetNumber(string inputStr)
{
    return int.Parse(inputStr.Split(' ')[0]);
}

static int CompareStrings(string no1, string no2)
{
    int result = 0;
    int number1 = GetNumber(no1);
    int number2 = GetNumber(no2);

    if ( number1 < number2)
    {
        result = -1;

    }
    else if ( number1 > number2)
    {
        result = 1;
    }
    return result;

}

List<string> strings = new List<string> { "2 hej", "10 hej", "1 hej", "3 hej"};

Console.WriteLine("List before sorting");
PrintStringList(strings);

strings.Sort();

Console.WriteLine("List after sorting:");
PrintStringList(strings);

strings.Sort(CompareStrings);

Console.WriteLine("List after sorting with comparison of numbers");
PrintStringList(strings);