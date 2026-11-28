using System;
using System.Collections.Generic;

public class Program
{
    public string[] FindingString(object[] objects)
    {
        List<string> result = new List<string>();

        foreach (object obj in objects)
        {
            string str = obj as string;

            if (str != null)
            {
                result.Add(str);
            }
        }

        return result.ToArray();
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("Enter values separated by colon");
        string input = Console.ReadLine();

        string[] values = input.Split(':');
        object[] objects = new object[values.Length];

        for (int i = 0; i < values.Length; i++)
        {
            int intValue;
            double doubleValue;
            bool boolValue;

            if (int.TryParse(values[i], out intValue))
                objects[i] = intValue;
            else if (double.TryParse(values[i], out doubleValue))
                objects[i] = doubleValue;
            else if (bool.TryParse(values[i], out boolValue))
                objects[i] = boolValue;
            else if (values[i].Length == 1)
                objects[i] = values[i][0];
            else
                objects[i] = values[i];
        }

        Program obj = new Program();
        string[] result = obj.FindingString(objects);

        foreach (string item in result)
        {
            Console.WriteLine(item);
        }
    }
}