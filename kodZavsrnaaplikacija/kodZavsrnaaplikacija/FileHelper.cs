using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class FileHelper
{
    private static string path = "data.csv";

    public static void Save(Person p)
    {
        File.AppendAllText(path, p.ToString() + Environment.NewLine);
    }

    public static List<Person> Load()
    {
        if (!File.Exists(path))
            return new List<Person>();

        return File.ReadAllLines(path)
                   .Select(line => Person.FromString(line))
                   .ToList();
    }

    public static void Delete(string oib)
    {
        var people = Load();
        people = people.Where(p => p.OIB != oib).ToList();

        File.WriteAllLines(path, people.Select(p => p.ToString()));
    }
}