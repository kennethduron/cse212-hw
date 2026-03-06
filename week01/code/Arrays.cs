using System;
using System.Collections.Generic;

public static class Arrays
{
    /// <summary>
    /// Returns an array of multiples of 'number'.
    /// Example: MultiplesOf(7,5) → {7,14,21,28,35}
    /// </summary>
    public static double[] MultiplesOf(double number, int length)
    {
        double[] result = new double[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = number * (i + 1);
        }

        return result;
    }

    /// <summary>
    /// Rotate list to the right by 'amount'.
    /// Example:
    /// {1,2,3,4,5,6,7,8,9} rotate by 3 →
    /// {7,8,9,1,2,3,4,5,6}
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        int count = data.Count;

        if (count == 0)
            return;

        // Normalize amount (if amount is larger than list size)
        amount = amount % count;

        if (amount == 0)
            return;

        // Copy last 'amount' elements
        List<int> temp = new List<int>();

        for (int i = count - amount; i < count; i++)
        {
            temp.Add(data[i]);
        }

        // Shift remaining elements to the right
        for (int i = count - 1; i >= amount; i--)
        {
            data[i] = data[i - amount];
        }

        // Copy temp values to front
        for (int i = 0; i < temp.Count; i++)
        {
            data[i] = temp[i];
        }
    }
}