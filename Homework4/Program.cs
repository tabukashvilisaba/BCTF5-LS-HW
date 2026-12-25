// #region problem1
//
// Console.WriteLine("enter first exam result:");
//
// bool isValidA=int.TryParse(Console.ReadLine(), out int a);
//
// Console.WriteLine("enter second exam result:");
//
// bool isValidB=int.TryParse(Console.ReadLine(), out int b);
//
//
// Console.WriteLine("enter third exam result:");
//
// bool isValidC=int.TryParse(Console.ReadLine(), out int c);
//
//
// if (!(isValidA && isValidB && isValidC))
// {
//     Console.WriteLine("not valid inputs");
//     return;
// }
//
//
//
// bool IsValidScore(int score)
// {
//     return score >= 0 && score <= 100;
// }
//
// if (!(IsValidScore(a) && IsValidScore(b) && IsValidScore(c)))
// {
//     Console.WriteLine("scores must be between 0 and 100");
//     return;
// }
//
//
// double CalculateAverage(int a, int b, int c)
// {
//     return (a+b+c)/3.0;
// }
//
//
//
//
// string GetGrade(double score)
// {
//     if (score > 90) return "A";
//     
//     
//     else if (score > 80) return "B";
//     
//     
//     else if (score > 70) return "C";
//     
//     else if (score > 60) return "D";
//     
//     else if (score > 50) return "E";
//     else return "failed";
// }
//
//
//
// bool IsPassed(double score)
// {
//     return score > 50;
// }
//
//
// double average = CalculateAverage(a, b, c);
//
// Console.WriteLine($"Average: {average}");
// Console.WriteLine($"Grade: {GetGrade(average)}");
//
// if (IsPassed(average))
// {
//     Console.WriteLine("passed");
// }
// else
// {
//     Console.WriteLine("failed");
// }
//
//
//
//
// #endregion

#region problem2

Console.WriteLine("enter any number :");
bool isValid=int.TryParse(Console.ReadLine(), out int number);

while(!isValid)
{
    Console.WriteLine("not valid input! try again:");
    isValid=int.TryParse(Console.ReadLine(), out  number);
    
}


bool IsEven(int a)
{
    return a % 2 == 0;
}




bool IsPrime(int number)
{
    if (number < 2) return false;

    for (int i = 2; i <= number / i; i++)
    {
        if (number % i == 0) return false;
    }

    return true;
}




int CountDigits(int a)
{
    
    if (a == 0) return 1;
    
    int count = 0;
    while(a!=0)
    {
        count++;
        a /= 10;

    }

    return count;
}

int ReverseNumber(int number)
{
    int reversed = 0;

    while (number != 0)
    {
        int digit = number % 10;
        reversed = reversed * 10 + digit;
        number /= 10;
    }

    return reversed;
}



bool IsPositive(int a)
{
    return a > 0;
}



Console.WriteLine($"Even or odd: {(IsEven(number) ? "even" : "odd")}");
Console.WriteLine($"Prime: {(IsPrime(number) ? "yes" : "no")}");
Console.WriteLine($"Digits: {CountDigits(number)}");
Console.WriteLine($"Reversed: {ReverseNumber(number)}");
Console.WriteLine($"Positive: {(IsPositive(number) ? "yes" : "no")}");



#endregion

