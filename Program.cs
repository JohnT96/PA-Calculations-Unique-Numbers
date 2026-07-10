/*
Name: John Tenney
Date: July 10, 2026
Assignment: SDC220 Performance Assessment - Calculations & Unique Numbers
Description: This program collects 10 integer values, stores them in an
array, stores the unique values in a List, and calculates the count, sum,
and average for both collections.
*/

using System;
using System.Collections.Generic;

class CalculationsAndUniqueNumbers
{
    static void Main()
    {
        const int NUMBER_OF_VALUES = 10;

        int[] numbers = new int[NUMBER_OF_VALUES];
        List<int> uniqueNumbers = new List<int>();

        Console.WriteLine("John Tenney - Week 3 PA Calculations & Unique Numbers.");
        Console.WriteLine();

        for (int index = 0; index < numbers.Length; index++)
        {
            int value;

            while (true)
            {
                Console.Write("Please enter an integer value: ");

                if (int.TryParse(Console.ReadLine(), out value))
                {
                    break;
                }

                Console.WriteLine("Invalid input. Please enter a whole number.");
            }

            numbers[index] = value;

            if (!uniqueNumbers.Contains(value))
            {
                uniqueNumbers.Add(value);
            }
        }

        int arraySum = CalculateSum(numbers);
        int listSum = CalculateSum(uniqueNumbers);

        int arrayAverage = arraySum / numbers.Length;
        int listAverage = listSum / uniqueNumbers.Count;

        Console.WriteLine();
        Console.WriteLine($"The count of integers entered is: {numbers.Length}");
        Console.WriteLine($"The sum of integers entered is: {arraySum}");
        Console.WriteLine($"The average of integers entered is: {arrayAverage}");

        Console.WriteLine();
        Console.WriteLine($"The count of unique integers entered is: {uniqueNumbers.Count}");
        Console.WriteLine($"The sum of unique integers entered is: {listSum}");
        Console.WriteLine($"The average of unique integers entered is: {listAverage}");
    }

    // Calculates the sum of integers stored in an array.
    static int CalculateSum(int[] values)
    {
        int total = 0;

        foreach (int value in values)
        {
            total += value;
        }

        return total;
    }

    // Overloaded method that calculates the sum of integers stored in a List.
    static int CalculateSum(List<int> values)
    {
        int total = 0;

        foreach (int value in values)
        {
            total += value;
        }

        return total;
    }
}