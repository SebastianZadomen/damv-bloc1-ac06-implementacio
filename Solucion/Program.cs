using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.Security.Cryptography;
namespace Soluciones;
public class CelsiusToKelvin
{
    public static void Main()
    {
        const string MsgInput = "Enter temperature in Celsius:";
        const string MsgResult = "Temperature in Kelvin: ";

        double celsius, kelvin;

        Console.WriteLine(MsgInput);
        celsius = Convert.ToDouble(Console.ReadLine());
        kelvin = celsius + 273.15;

        Console.WriteLine(MsgResult+kelvin);

    }
}