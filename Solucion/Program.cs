using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.Security.Cryptography;
namespace Soluciones;
public class RectangleArea
{
    public static void Main()
    {
        const string MsgInput_Width = "Enter the width of the rectangle:";
        const string MsgInput_Height = "Enter the height of the rectangle:";
        const string MsgResult = "The area of the rectangle is: ";
        double width, height, area;
        Console.WriteLine(MsgInput_Width);
        width = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine(MsgInput_Height);
        height = Convert.ToDouble(Console.ReadLine());
        area = width * height;

        Console.WriteLine(MsgResult+area);

    }
}