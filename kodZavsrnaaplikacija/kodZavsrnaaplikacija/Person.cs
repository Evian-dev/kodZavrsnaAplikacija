public class Person
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string OIB { get; set; }

    public override string ToString()
    {
        return $"{Name},{Surname},{Email},{OIB}";
    }

    public static Person FromString(string line)
    {
        var parts = line.Split(',');
        return new Person
        {
            Name = parts[0],
            Surname = parts[1],
            Email = parts[2],
            OIB = parts[3]
        };
    }
}
