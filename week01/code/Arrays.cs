public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // TODO Problem 1 Start
        // Plan
        /*
        1. The function receives a starting number and how many multiples are needed.
        2. Create a double array with a size equal to the given length.
        3. Use a loop that runs from 1 to length.
        4. For each iteration, multiply the starting number by the loop counter.
        5. Store the result in the array at index (counter - 1).
        6. After the loop finishes, return the filled array.
        */

        double[] multiples = new double[length];

        for (int i = 1; i <= length; i++)
        {
            multiples[i - 1] = number * i;
        }

        return multiples;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // TODO Problem 2 Start
        /*
        PLAN:
        1. Get the total number of elements in the list.
        2. Use modulo to handle cases where amount equals the list size.
        3. If the amount is 0, no rotation is needed.
        4. Create a temporary list to store the rotated result.
        5. Copy the last 'amount' elements into the temporary list.
        6. Copy the remaining elements from the beginning of the list.
        7. Copy the values from the temporary list back into the original list.
        */

        int count = data.Count;
        amount = amount % count;

        if (amount == 0)
            return;

        List<int> rotated = new List<int>();

        // Add the last 'amount' elements
        for (int i = count - amount; i < count; i++)
        {
            rotated.Add(data[i]);
        }

        // Add the remaining elements
        for (int i = 0; i < count - amount; i++)
        {
            rotated.Add(data[i]);
        }

        // Copy back to the original list
        for (int i = 0; i < count; i++)
        {
            data[i] = rotated[i];
        }
    }
}
