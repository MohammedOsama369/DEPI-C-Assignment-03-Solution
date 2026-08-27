using System.Collections.Specialized;
using System.Drawing;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_03_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1- Write a program that takes a number from the user then print yes if that number can be divided by 3 and 4 otherwise print no.

            //int num;

            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //}
            //while (!isTheConversionOccur);

            //Console.Write("This number can be divided by 3 and 4 ? --> ");

            //if (num % 4 == 0 && num % 3 == 0)
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");

            #endregion


            #region 2- Write a program that allows the user to insert an integer then print negative if it is negative number otherwise print positive.

            //int num;

            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //}while (!isTheConversionOccur);

            //Console.Write("The sign of this number is : ");

            //if (num < 0)
            //    Console.WriteLine("negative");
            //else
            //    Console.WriteLine("positive");

            //// this solution based on the question text but Zero is neither positive nor negative.

            #endregion


            #region 3- Write a program that takes 3 integers from the user then prints the max element and the min element.
            //int x, y, z;
            //int min, max;

            //bool isTheConversionOccur = false;

            //Console.WriteLine("Enter the first Number.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out x);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter the second Number.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out y);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter the third Number.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out z);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //min = int.Min(x, int.Min(y, z));
            //max = int.Max(x, int.Max(y, z));

            //Console.WriteLine("the min number of them is : " + min);
            //Console.WriteLine("the max number of them is : " + max);

            #endregion


            #region 4- Write a program that allows the user to insert an integer number then check If a number is even or odd.

            //int num;
            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //Console.Write("The number is : ");

            //if (num % 2 == 0)
            //    Console.WriteLine("Even");
            //else
            //    Console.WriteLine("Odd");

            #endregion


            #region 5- Write a program that takes character from the user then if it is a vowel chars(a, e, I, o, u) then print(vowel) otherwise print(consonant).

            //Console.Write("Enter a character : ");

            //int c = Console.Read();
            //char ch = Convert.ToChar(c);

            //Console.Write("Its type is : ");

            //if (ch == 'a' ||  ch == 'e' ||  ch == 'i' ||  ch == 'o' || ch == 'u' ||
            //    ch == 'A' || ch == 'E' || ch == 'I' || ch == 'O' || ch == 'U')
            //    Console.WriteLine("Vowel");
            //else
            //    Console.WriteLine("Consonant");

            #endregion


            #region 6- Write a program that allows the user to insert an integer then print all numbers between 1 to that number.


            //int num;
            //bool isTheConversionOccur = false;

            //do
            //{            
            //    Console.Write("Enter a valid number is more than or equal one : ");

            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);

            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //    if (num < 1 && isTheConversionOccur)
            //    {
            //        Console.WriteLine("!!!! The valid number must be more than or equal one !!!!");
            //        isTheConversionOccur = false;
            //    }    
            //} while (!isTheConversionOccur);

            //Console.Write($"Numbers between 1 and {num} are : ");

            //for (int i = 1; i <= num; i++)
            //{
            //    Console.Write(i + " ");
            //}

            #endregion


            #region 7- Write a program that allows the user to insert an integer then print a multiplication table up to 12.

            //int num;
            //bool isTheConversionOccur = false;
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //Console.WriteLine("The multiplication table for this number is :");

            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.Write("\t\t\t\t\t\t");
            //    Console.WriteLine($"{num} \t * \t {i} \t = \t {num * i}");
            //}

            #endregion


            #region 8- Write a program that allows to user to insert number then print all even numbers between 1 to this number

            //int num;
            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid number is more than or equal one : ");

            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);

            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //    if (num < 1 && isTheConversionOccur)
            //    {
            //        Console.WriteLine("!!!! The valid number must be more than or equal one !!!!");
            //        isTheConversionOccur = false;
            //    }
            //} while (!isTheConversionOccur);

            //Console.Write($"Even numbers between 1 and {num} are : ");

            //for (int i = 1; i <= num; i++)
            //{
            //    if (i % 2 == 0)
            //        Console.Write(i + " ");
            //}

            #endregion


            #region 9- Write a program that takes two integers then prints the power.

            //int num, pow;

            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid power number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out pow);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //int result = 1;

            //for (int i = 1; i <= pow; i++)
            //{
            //    result *= num;
            //}

            //Console.WriteLine("Then, {0} power {1} equal {2}", num, pow, result);

            #endregion


            #region 10- Write a program to enter marks of five subjects and calculate total, average and percentage.

            //double num1, num2, num3, num4, num5;
            //double total = 0.0, average, percentage;

            //bool isTheConversionOccur = false;

            //Console.WriteLine("Enter the first mark.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out num1);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter the second mark.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out num2);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter the third mark.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out num4);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter the fourth mark.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out num5);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter the fifth mark.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out num3);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //total += num1 + num2 + num3 + num4 + num5;
            //average = total / 5;
            //percentage = (total / 500) * 100;

            //Console.WriteLine("Total = " + total);
            //Console.WriteLine("Average = " + average);
            //Console.WriteLine("Percentage = " + percentage + "%");

            //// I solved it by best way (double not int).

            #endregion


            #region 11- Write a program to input the month number and print the number of days in that month.

            //int num;
            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid month number is more than or equal 1 and less than or equal 12 : ");

            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);

            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //    if ((num < 1 || num > 12) && isTheConversionOccur)
            //    {
            //        Console.WriteLine("!!!! The valid month number must be more than or equal 1 and less than or equal 12 !!!!");
            //        isTheConversionOccur = false;
            //    }
            //} while (!isTheConversionOccur);

            //switch (num)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        Console.WriteLine("The month has 31 days.");
            //        break;
            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        Console.WriteLine("The month has 30 days.");
            //        break;
            //    case 2:
            //        Console.WriteLine("The month has 28 or 29 days.");
            //        break;
            //}

            #endregion


            #region 12- Write a program to create a Simple Calculator.

            //int num1,num2;  
            //bool isTheConversionOccur = false;

            //Console.WriteLine("Enter the first Number.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num1);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //Console.WriteLine("----------------------------------------------------\n");

            //Console.Write("Enter the operation ( + , - , * , / , % ) : ");

            //int ch = Console.Read();
            //char c = Convert.ToChar(ch);

            //Console.WriteLine("----------------------------------------------------\n");


            //isTheConversionOccur = false;

            //Console.WriteLine("Enter the second Number.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num2);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //Console.WriteLine("----------------------------------------------------\n");

            //switch(c)
            //{
            //    case '+':
            //        Console.WriteLine($"{num1} {c} {num2} = {num1 + num2} ");
            //        break;

            //    case '-':
            //        Console.WriteLine($"{num1} {c} {num2} = {num1 - num2} ");
            //        break;

            //    case '*':
            //        Console.WriteLine($"{num1} {c} {num2} = {num1 * num2} ");
            //        break;

            //    case '%':
            //        if (num2 != 0)
            //            Console.WriteLine($"{num1} {c} {num2} = {num1 % num2} ");
            //        else
            //            Console.WriteLine("Math error, Due to devision by 0.");
            //        break;

            //    case '/':
            //        if (num2 != 0)
            //            Console.WriteLine($"{num1} {c} {num2} = {num1 / num2} ");
            //        else
            //            Console.WriteLine("Math error, Due to devision by 0.");
            //        break;

            //    default:
            //        Console.WriteLine($"!!!! Invalid Operation, because {c} is not a valid operation. !!!!");
            //        break;
            //}

            #endregion


            #region 13- Write a program to allow the user to enter a string and print the REVERSE of it.

            //Console.Write("Enter a string : ");
            //string s = Console.ReadLine();
            //Console.Write("The Reverse of this string is : ");
            //for (int i = s.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(s[i]);
            //}

            #endregion


            #region 14- Write a program to allow the user to enter int and print the REVERSED of it

            //int num;
            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid positive number : ");

            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);

            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //    if (num < 0 && isTheConversionOccur)
            //    {
            //        Console.WriteLine("!!!! The valid number must not be negative !!!!");
            //        isTheConversionOccur = false;
            //    }
            //} while (!isTheConversionOccur);

            //int rev = 0;
            //int num2 = num;
            //while(num != 0)
            //{
            //    rev *= 10;
            //    rev += num % 10;
            //    num /= 10;
            //}

            //Console.Write("The reverse of {0} is {1}", num2, rev);

            #endregion


            #region 15- Write a program in C# Sharp to find prime numbers within a range of numbers.

            //int num1, num2;
            //bool isTheConversionOccur = false;

            //Console.WriteLine("Enter the first Number.");

            //do
            //{
            //    Console.Write("Enter a valid number is more than or equal one : ");

            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num1);

            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //    if (num1 < 0 && isTheConversionOccur)
            //    {
            //        Console.WriteLine("!!!! The valid number must not be negative !!!!");
            //        isTheConversionOccur = false;
            //    }
            //} while (!isTheConversionOccur);


            //isTheConversionOccur = false;

            //Console.WriteLine("Enter the second Number.");

            //do
            //{
            //    Console.Write("Enter a valid number is more than or equal one : ");

            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num2);

            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //    if (num2 < 0 && isTheConversionOccur)
            //    {
            //        Console.WriteLine("!!!! The valid number must not be negative !!!!");
            //        isTheConversionOccur = false;
            //    }
            //} while (!isTheConversionOccur);

            //int s = 0;

            //for (int i = num1; i <= num2; i++)
            //{

            //    for (int j = 2; j <= i; j++)
            //    {
            //        if (i % j == 0)
            //            s++;

            //    }
            //    if (s == 1)
            //        Console.Write(i + " ");
            //    s = 0;
            //}

            #endregion


            #region 16- Write a program in C# Sharp to convert a decimal number into binary without using an array.

            //int num;
            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid number to convert : ");

            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out num);

            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //    if (num < 0 && isTheConversionOccur)
            //    {
            //        Console.WriteLine("!!!! The valid number must not be negative !!!!");
            //        isTheConversionOccur = false;
            //    }
            //} while (!isTheConversionOccur);

            //int num2 = num;
            //string r = "";

            //while (num != 0)
            //{
            //    r = (num % 2).ToString() + r;
            //    num /= 2;
            //}
            //if (num2 == 0)
            //    Console.WriteLine($"The binary of {num2} is 0.");
            //else
            //    Console.WriteLine($"The binary of {num2} is {r}.");

            #endregion


            #region 17- Create a program that asks the user to input three points (x1, y1), (x2, y2), and(x3, y3), and determines whether these points lie on a single straight line.

            //double x1, y1, x2, y2, x3, y3;

            //bool isTheConversionOccur = false;

            //Console.WriteLine("Enter x1.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out x1);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter y1.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out y1);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter x2.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out x2);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter y2.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out y2);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter x3.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out x3);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //isTheConversionOccur = false;

            //Console.WriteLine("Enter y3.");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out y3);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //if (((y2 - y1) * (x3 - x1)) == ((y3 - y1) * (x2 - x1)))
            //{
            //    Console.WriteLine("The three points lie on a single straight line.");
            //}
            //else
            //{
            //    Console.WriteLine("The three points do not lie on a single straight line.");
            //}

            #endregion


            #region 18- Within a company, the efficiency of workers is evaluated based on the duration required to complete a specific task.A worker's efficiency level is determined as follows:

            //double hours;

            //bool isTheConversionOccur = false;
            //Console.WriteLine("Enter the time taken by the worker (in hours).");
            //do
            //{
            //    Console.Write("Enter a valid number: ");
            //    isTheConversionOccur = double.TryParse(Console.ReadLine(), out hours);
            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //} while (!isTheConversionOccur);

            //if (hours >= 2 && hours < 3)
            //{
            //    Console.WriteLine("Highly efficient");
            //}
            //else if (hours >= 3 && hours < 4)
            //{
            //    Console.WriteLine("Increase your speed");
            //}
            //else if (hours >= 4 && hours <= 5)
            //{
            //    Console.WriteLine("Training is required to improve your speed");
            //}
            //else if (hours > 5)
            //{
            //    Console.WriteLine("You are required to leave the company");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid time");
            //}

            #endregion


            #region 19- Write a program that prints an identity matrix using for loop, in other words takes a value n from the user and shows the identity table of size n* n.

            //int n;
            //bool isTheConversionOccur = false;

            //do
            //{
            //    Console.Write("Enter a valid size of matrix : ");

            //    isTheConversionOccur = int.TryParse(Console.ReadLine(), out n);

            //    Console.Write("Is a valid number? --> ");
            //    Console.WriteLine(isTheConversionOccur);
            //    if (n < 1 && isTheConversionOccur)
            //    {
            //        Console.WriteLine("!!!! The valid number must be more than or equal one !!!!");
            //        isTheConversionOccur = false;
            //    }
            //} while (!isTheConversionOccur);

            //int[,] matrix = new int[n, n];

            //for (int i  = 0; i < n; i++)
            //    for (int j = 0; j < n; j++)
            //    {
            //        if (i == j)
            //            matrix[i, j] = 1;
            //        else
            //            matrix[i, j] = 0;
            //    }

            //Console.WriteLine("The identity table of size {0} * {0} is : ", n);

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("\t\t\t\t\t");
            //    for (int j = 0; j < n; j++)
            //    {
            //        Console.Write(matrix[i,j] + "\t");
            //    }
            //    Console.WriteLine();
            //}

            #endregion


            #region 20- Write a program in C# Sharp to find the sum of all elements of the array.

            //Console.Write("Enter the size of the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];
            //int sum = 0;

            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Enter element " + (i + 1) + ": ");
            //    arr[i] = Convert.ToInt32(Console.ReadLine());

            //    sum += arr[i];
            //}

            //Console.WriteLine("Sum of all elements = " + sum);

            #endregion


            #region 21- Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.

            //Console.Write("Enter the size of the arrays: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr1 = new int[n];
            //int[] arr2 = new int[n];
            //int[] merged = new int[2 * n];

            //Console.WriteLine("Enter elements of first array in ascending order:");

            //for (int i = 0; i < n; i++)
            //{
            //    arr1[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Console.WriteLine("Enter elements of second array in ascending order:");

            //for (int i = 0; i < n; i++)
            //{
            //    arr2[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //int a = 0;
            //int b = 0;
            //int k = 0;

            //while (a < n && b < n)
            //{
            //    if (arr1[a] <= arr2[b])
            //    {
            //        merged[k] = arr1[a];
            //        a++;
            //    }
            //    else
            //    {
            //        merged[k] = arr2[b];
            //        b++;
            //    }

            //    k++;
            //}

            //while (a < n)
            //{
            //    merged[k] = arr1[a];
            //    a++;
            //    k++;
            //}

            //while (b < n)
            //{
            //    merged[k] = arr2[b];
            //    b++;
            //    k++;
            //}

            //Console.WriteLine("Merged array:");

            //for (int i = 0; i < 2 * n; i++)
            //{
            //    Console.Write(merged[i] + " ");
            //}

            #endregion


            #region 22- Write a program in C# Sharp to count the frequency of each element of an array.

            //Console.Write("Enter the size of the array : ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];
            //int[] freq = new int[10];

            //Console.WriteLine("Enter elements of the array and must be in ( 0 : 9 ) : ");

            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //    if (arr[i] < 0 || arr[i] > 9)
            //    {
            //        Console.WriteLine("!!!! The elements must be in ( 0 : 9 ) !!!!");
            //        i--;
            //    }
            //    else
            //        freq[arr[i]]++;
            //}

            //for (int i = 0; i <= 9; i++)
            //{
            //    Console.WriteLine($"the num {i} repeted : {freq[i]} times.");
            //}

            #endregion


            #region 23- Write a program in C# Sharp to find maximum and minimum element in an array

            //Console.Write("Enter the size of the array : ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter elements of the array : ");

            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Array.Sort(arr);

            //Console.WriteLine($"The minimum number in the array is {arr[0]}");
            //Console.WriteLine($"The maximum number in the array is {arr[n - 1]}");

            #endregion


            #region 24- Write a program in C# Sharp to find the second largest element in an array

            //Console.Write("Enter the size of the array : ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter elements of the array : ");

            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Array.Sort(arr);
            //if (n >= 2)
            //    Console.WriteLine($"The second maximum number in the array is {arr[n - 2]}");
            //else
            //    Console.WriteLine($"There is no a second maximum number in this array, because it size is less than 2.");

            #endregion


            #region 25- Consider an Array of Integer values with size N, having values as in this Example

            //Console.Write("Enter the size of the array : ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter elements of the array : ");

            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //int r = 0, d = 0, num = 0;

            //for (int i = 0; i < n; i++)
            //{
            //    for (int  j = 0; j < n; j++)
            //    {
            //        if (arr[i] == arr[j] && i != j)
            //        {
            //            if (i > j)
            //                r = i - j - 1;
            //            else if (i < j)
            //                r = j - i - 1;
            //            if (d < r)
            //            {
            //                d = r;
            //                r = 0;
            //                num = arr[j];
            //            }
            //        }
            //    }

            //}

            //Console.WriteLine("The longest distance between Two equal cells ( {0} , {0} ) is : {1}.", num, d);

            #endregion


            #region 26- Given a list of space separated words, reverse the order of the words.

            //Console.Write("Enter the string you want to reverse : ");

            //string[] st = Console.ReadLine().Split(" ");

            //Console.Write("The string after reversing it is : ");

            //for (int i = st.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(st[i] + " ");
            //}

            #endregion


            #region 27- Write a program to create two multidimensional arrays of same size. Accept value from user and store them in first array. Now copy all the elements of first array on second array and print second array.

            //Console.Write("Enter number of rows: ");

            //int rows = Convert.ToInt32(Console.ReadLine());

            //Console.Write("Enter number of columns: ");
            //int columns = Convert.ToInt32(Console.ReadLine());

            //int[,] arr1 = new int[rows, columns];
            //int[,] arr2 = new int[rows, columns];

            //Console.WriteLine("Enter the elements of the first array:");

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < columns; j++)
            //    {
            //        Console.Write($"Element [{i},{j}]: ");
            //        arr1[i, j] = Convert.ToInt32(Console.ReadLine());
            //    }
            //}

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < columns; j++)
            //    {
            //        arr2[i, j] = arr1[i, j];
            //    }
            //}

            //Console.WriteLine("\nSecond array after coping it from first array :");

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < columns; j++)
            //    {
            //        Console.Write(arr2[i, j] + "\t");
            //    }

            //    Console.WriteLine();
            //}

            #endregion


            #region 28- Write a Program to Print One Dimensional Array in Reverse Order.

            //Console.Write("Enter the size of the array: ");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter the elements : ");

            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Console.WriteLine("Array in reverse order : ");

            //for (int i = n - 1; i >= 0; i--)
            //{
            //    Console.Write(arr[i] + " ");
            //}

            #endregion
        }
    }
}
