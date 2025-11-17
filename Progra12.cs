using System;

// Задание 1: struct Color
public struct Color
{
    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }

    public Color(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }

    public override string ToString() => $"RGB({R}, {G}, {B})";
}

// Задание 2: class Order
public class Order
{
    public int Id { get; set; }
    public decimal Total { get; set; }
}

// Задание 3: enum FileAccess + struct File
[Flags]
public enum FileAccess
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4
}

public struct File
{
    public FileAccess Permissions { get; set; }

    public bool CanRead() => (Permissions & FileAccess.Read) != 0;
    public bool CanWrite() => (Permissions & FileAccess.Write) != 0;
}

// Задание 4: struct Weather с nullable
public struct Weather
{
    public string City { get; set; }
    public double? Temperature { get; set; }

    public override string ToString()
    {
        string tempStr = Temperature.HasValue ? $"{Temperature}°C" : "Нет данных";
        return $"{City}: {tempStr}";
    }
}

// Задание 5: enum Status + class Employee
public enum EmploymentStatus
{
    Active,
    OnLeave,
    Terminated
}

public class Employee
{
    public string Name { get; set; }
    public DateTime? HireDate { get; set; }
    public EmploymentStatus Status { get; set; }

    public int GetYearsWorked()
    {
        if (!HireDate.HasValue)
            return -1;

        int years = DateTime.Now.Year - HireDate.Value.Year;
        if (DateTime.Now.Month < HireDate.Value.Month ||
            (DateTime.Now.Month == HireDate.Value.Month && DateTime.Now.Day < HireDate.Value.Day))
        {
            years--;
        }
        return years;
    }

    public override string ToString()
    {
        string hireInfo = HireDate.HasValue
            ? $"стаж: {GetYearsWorked()} лет"
            : "стаж: не указан";

        return $"{Name}, статус: {Status}, {hireInfo}";
    }
}

