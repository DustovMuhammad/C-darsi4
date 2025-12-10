//ClassTask:
//Task1:
// int rek(int a)
// {
//     int r = 1;
//     for(int i = 1; i <= a; i++)
//     {
//         r *= i;
//     }
//     return r;
// }
// System.Console.WriteLine(rek(5));


//Task3:
// void DoubleFactorial(int a)
// {
//     int r = 1;
//     for(int i = 1;  i <= a; i++)
//     {
//         if(i % 2 != 0)
//         {
//             r *= i;
//         }
//     }
//     System.Console.WriteLine(r);
// }
// DoubleFactorial(9);



//HomeTask:
//Task1:
// string name(int a)
// {
//     if (a == 1)
//     {
//         return "1";
//     }
//     return name(a - 1) + " " + a;
// }
// System.Console.WriteLine(name(10));


//Task 2:
// string name(int a)
// {
//     int cnt = 0;
//     cnt++;
//     if (a == 1 && cnt!=1)
//     {
//         return "10";
//     }
//     else if (a== 1 && cnt==1)
//     {
//         return "1";
//     }
//     return a + " " + name(a - 1);
// }
// System.Console.WriteLine(name(10));


//Task 3:
// int name(int a)
// {
//     if (a==1)
//     {
//         return 1;
//     }
//     var b = name(a - 1) + a;
//     return b;
// }
// System.Console.WriteLine(name(10));


//Task 4:
// void name(int n)
// {
//     if (n < 10)
//     {
//         System.Console.Write(n + " ");
//         return;
//     }
//     name(n / 10);
//     int last = n % 10;
//     System.Console.Write(last + " ");
// }
//     int a = 1234; 
//     name(a);