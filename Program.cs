// //Zadacha1

// int a = Convert.ToInt32(Console.ReadLine());

// power(a);

// int power(int a)
// {
//     int cnt = 1;

//     for (int i = 1; i <= a; i++)
//     {
//         Console.Write(i + " ");
//     }

//     return cnt;
// }
//Zadacha2

// int a = Convert.ToInt32(Console.ReadLine());

// power(a);

// int power(int a)
// {
//     int cnt = 1;

//     for (int i = a; i >= 1; i--)
//     {
//         Console.Write(i + " ");
//     }

//     return cnt;
// }

//Zadacha3

// int n = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(sum(n));

// int sum(int n)
// {
//     if (n == 0)
//     {
//         return 0;
//     }

//     return n + sum(n - 1);
// }

//Zadacha4

// int n=Convert.ToInt32(Console.WriteLine());
// digits (n);
// void digits(int n)
// {
//     if (n < 10)
//     {
//         return n;
//     }
//     digits(n / 10);
//     Console.Write(" " + n % 10);
// }

//Zadacha5
// int chapana =Convert.ToInt32(Console.ReadLine());
// int reverse =ReverseNumber(chapana);
// System.Console.WriteLine(reverse);
// int ReverseNumber (int a)
// {
//     int rev=0;
//     for (int i = a; i > 0; i/=10)
//     {
//         rev=rev*10+i%10;
//     }
//     return rev;
// }

//Zadacha6


//Zadacha6

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// even(a, b);
// void even(int a, int b)
// {
//     if (a > b)
//     {
//         return;
//     }
//     if (a % 2 == 0)
//     {
//         Console.Write(a + " ");
//     }
//     even(a + 1, b);
// }


//Zadacha7

// int a =Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(IsFak(a));

// int IsFak(int a)
// {
//     int sum =1;
//     for (int i = 1; i <=a; i++)
//     {
//         sum*=i;
//     }
//     return sum;
// }


//Zadacha8

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(sum);

// int Power(int a, int b)
// {
//     int sum =1;
//     for (int i = 1; i <=b; i++)
//     {
//      sum*=a;   
//     }
//     return sum;
// }

//Zadacha10

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// bool faster =Isfaster(a,b);
// System.Console.WriteLine(faster);
// bool Isfaster (int a, int b)
// {
//     if (a < b)
//     {
//         return true;
//     }
//     return false;
// }