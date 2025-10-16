using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.Security.Cryptography;
namespace Soluciones;
public class EuroToDollar
{
    /*ALGORITHM EuroToDollar
    CONSTANTS
        EXCHANGE_RATE <- 1.12
        MSG_INPUT <- "Enter amount in euros:"
        MSG_RESULT <- "Amount in dollars:"
    VARIABLES
        euros, dollars: REAL
    BEGIN
        WRITE MSG_INPUT
        READ euros
        dollars <- euros * EXCHANGE_RATE
        WRITE MSG_RESULT, dollars
END
*/
    public static void Main()
    {
        const float ExchangeRate = 1.12F;
        const string MsgInput = "Enter amount in euros:";
        const string MsgResult = "Amount in dollars: ";
        float euros, dollars;
        Console.WriteLine(MsgInput);
        euros = Convert.ToSingle(Console.ReadLine());

        dollars = euros * ExchangeRate;

        Console.WriteLine(MsgResult+ dollars);

    }
}