using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.Security.Cryptography;
namespace Soluciones;
public class SumTwoNumbers
{
    public static void Main()
    {
        const string MsgInput1 = "Enter the first integer:";
        const string MsgInput2 = "Enter the second integer:";
        const string MsgResult = "The sum is:";

        int num1, num2, sum;

        Console.WriteLine(MsgInput1);
        num1 = Convert.ToInt16(Console.ReadLine());
        Console.WriteLine(MsgInput2);
        num2 = Convert.ToInt16(Console.ReadLine());

        sum = num1 + num2;

        Console.WriteLine(sum);

    }
}