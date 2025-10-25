using System;
using System.Collections.Generic;

// Interface for school members
public interface ISchoolMember
{
    void DisplayInfo();
    void PerformDuty();
}

// Abstract base class
public abstract class SchoolMember : ISchoolMember
{
    private string name;
    private int age;

    // Event for alerts
    public delegate void AlertHandler(string message);
    public event AlertHandler OnAlert;

    public SchoolMember(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty");
        if (age <= 0)
            throw new ArgumentException("Age must be positive");

        this.name = name;
        this.age = age;

        SchoolStatistics.IncrementTotalMembers();
    }

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty");
            name = value;
        }
    }

    public int Age
    {
        get => age;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("Age must be positive");
            age = value;
        }
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name} | Age: {Age}");
    }

    public void CheckAlertCondition(string condition)
    {
        if (!string.IsNullOrEmpty(condition))
            OnAlert?.Invoke($"Alert for {Name}: {condition}");
    }

    public abstract void PerformDuty();
}

// Derived classes

public class Student : SchoolMember
{
    public double Grade { get; private set; }

    public Student(string name, int age, double grade)
        : base(name, age)
    {
        Grade = grade;
    }

    public override void PerformDuty()
    {
        Console.WriteLine($"{Name} is studying for exams.");
        if (Grade < 60)
            CheckAlertCondition("Low grade warning!");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Grade: {Grade}");
    }
}

public class Teacher : SchoolMember
{
    public string Subject { get; set; }

    public Teacher(string name, int age, string subject)
        : base(name, age)
    {
        Subject = subject;
    }

    public override void PerformDuty()
    {
        Console.WriteLine($"{Name} is teaching {Subject}.");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Subject: {Subject}");
    }
}

public class Administrator : SchoolMember
{
    public string Role { get; set; }

    public Administrator(string name, int age, string role)
        : base(name, age)
    {
        Role = role;
    }

    public override void PerformDuty()
    {
        Console.WriteLine($"{Name} is managing the school as {Role}.");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Role: {Role}");
    }
}

// Class to manage all members
public class School
{
    private List<SchoolMember> members = new List<SchoolMember>();

    public void AddMember(SchoolMember member)
    {
        members.Add(member);
        member.OnAlert += HandleAlert;
    }

    private void HandleAlert(string message)
    {
        Console.WriteLine($"[ALERT]: {message}");
    }

    public void ShowAllMembers()
    {
        Console.WriteLine("\n=== School Members ===");
        foreach (var member in members)
        {
            member.DisplayInfo();
            Console.WriteLine();
        }
    }

    public void PerformAllDuties()
    {
        Console.WriteLine("\n=== Members Performing Duties ===");
        foreach (var member in members)
        {
            member.PerformDuty();
        }
    }
}

// Static class for statistics
public static class SchoolStatistics
{
    public static int TotalMembers { get; private set; } = 0;

    public static void IncrementTotalMembers()
    {
        TotalMembers++;
    }
}

// Main program
public class Program
{
    public static void Main()
    {
        var school = new School();

        var s1 = new Student("Alice", 17, 85);
        var s2 = new Student("Bob", 16, 45);
        var t1 = new Teacher("Mr. Smith", 40, "Mathematics");
        var a1 = new Administrator("Mrs. Johnson", 50, "Principal");

        school.AddMember(s1);
        school.AddMember(s2);
        school.AddMember(t1);
        school.AddMember(a1);

        Console.WriteLine($"Total Members: {SchoolStatistics.TotalMembers}\n");

        school.ShowAllMembers();

        school.PerformAllDuties();
    }
}
