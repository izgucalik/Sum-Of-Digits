using System;

public class Program
{
    static public void Main (string[] args)
    {
        //Get a 3-digit number from the user
        Console.Write("Enter a 3-digit number: ");
        int number = int.Parse(Console.ReadLine());
        int hundreds, tens, ones;
        int total;
        
        hundreds = number / 100;
        ones = number % 10;
        tens = (number % 100) / 10;
        
        total = hundreds + tens + ones;
        Console.WriteLine("The sum of the digits is: " + total);
       
       
       Console.ReadLine();
        
        
       
    }

}
