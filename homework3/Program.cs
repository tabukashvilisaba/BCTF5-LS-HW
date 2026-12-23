#region problem1


Console.WriteLine("enter first array length:");
int.TryParse(Console.ReadLine(), out int a);
Console.WriteLine("enter second array length:");
int.TryParse(Console.ReadLine(), out int b);

int[] arr1 = new int[a];
int[] arr2 = new int[b];

for (int i = 0; i < a; i++)
{
    int.TryParse(Console.ReadLine(), out  arr1[i]);
}


for (int i = 0; i < b; i++)
{
    int.TryParse(Console.ReadLine(), out  arr2[i]);
}

int[] answer = new int[a + b];
for (int i = 0; i < a + b; i++)
{
    if (i < a)
    {
        answer[i] = arr1[i];
    }
    else
    {
        answer[i] = arr2[i-arr1.Length];
    }
}

Console.Write("[");
for (int i = 0; i < a + b; i++)
{
    if (i == a + b - 1)
    {
        Console.Write(answer[i]);
    }
    else
    {
        Console.Write(answer[i] + ",");
    }
}

Console.Write("]");

#endregion




#region problem2


Console.WriteLine("enter array length");
int.TryParse(Console.ReadLine(), out int n);
int[] arr = new int[n];
Console.WriteLine("now enter array elements");
for (int i = 0; i<n; i++)
{
    int.TryParse(Console.ReadLine(), out arr[i]);
}

Console.WriteLine("now enter targetSum");

int.TryParse(Console.ReadLine(), out int targetSum);



int count = 0;

for (int i = 0; i < n; i++)
{
    
    for (int j = i + 1; j < n; j++)
    {
        if (arr[i] + arr[j] == targetSum)
        {

            count++;
        }
        
    }
}

int[,] result = new int[count, 2];

int index = 0;


for (int i = 0; i < n; i++)
{
    for (int j = i + 1; j < n; j++)
    {
        if (arr[i] + arr[j] == targetSum)
        {
            result[index, 0] = arr[i];
            result[index, 1] = arr[j];
            index++;
        }
    }
}

Console.Write("[");
for (int i = 0; i < count; i++)
{
    if (i == count - 1)
    {
        Console.Write($"[{result[i, 0]},{result[i, 1]}]");
    }
    else
    {
        Console.Write($"[{result[i, 0]},{result[i, 1]}],");
    }
    
}

Console.Write("]");



#endregion