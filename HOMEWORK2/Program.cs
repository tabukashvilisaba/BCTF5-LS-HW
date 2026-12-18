


#region problem1


Console.WriteLine("enter number:");

int.TryParse(Console.ReadLine(), out int a);

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{a}*{i}={a*i}");
}


#endregion



#region problem2



Console.WriteLine("enter number:");

int.TryParse(Console.ReadLine(), out int b);
int sum = 0;
for (int i = 0; i <= b; i++)
{
    if (i % 2 == 0)
    {
        sum += i;
    }
    
}


Console.WriteLine("sum of even numbers is "+sum);


#endregion




#region problem3


int number=5;


Console.WriteLine("try to guess secret number :");

int.TryParse(Console.ReadLine(), out int c);

bool isCorrect = (number == c);

while (!isCorrect)
{
    Console.WriteLine("wrong! try again :");
    int.TryParse(Console.ReadLine(), out  c);
    isCorrect = (number == c);
}

Console.WriteLine("congratulations!");





#endregion