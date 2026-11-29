using System;

class Student
{
    public string Name { get; private set; }
    public int Age { get; private set; }
    public string Course { get; private set; }
    public bool NeedsHostel { get; private set; }
    public string RoomType { get; private set; } = "";
    public double CourseFee { get; private set; }
    public double TotalFees { get; private set; }

    public Student(string name, int age, string course, double courseFee)
    {
        Name = name;
        Age = age;
        Course = course;
        TotalFees = CourseFee = courseFee;
    }

    public void OptForHostel(string roomType, double hostelFee)
    {
        NeedsHostel = true;
        RoomType = roomType;
        TotalFees += hostelFee;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("\n--- ADMISSION CONFIRMED ---");
        Console.WriteLine($"Name : {Name}");
        Console.WriteLine($"Age : {Age}");
        Console.WriteLine($"Course : {Course} (${CourseFee})");
        Console.WriteLine($"Hostel : {(NeedsHostel ? "Yes" : "No")}");
        if (NeedsHostel)
            Console.WriteLine($"Room : {RoomType}");
        Console.WriteLine($"Total Fees: ${TotalFees}");
        Console.WriteLine("---------------------------\n");
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Enter Age: ");
        int.TryParse(Console.ReadLine(), out int age);
        Console.WriteLine("\n--- Available Courses ---\n1. BCA: $40000 | 2. BTech: $80000 | 3. BBA: $50000");
        Console.Write("Enter choice (1-3): ");
        var (course, fee) = Console.ReadLine() switch
        {
            "1" => ("BCA", 40000.0),
            "2" => ("BTech", 80000.0),
            "3" => ("BBA", 50000.0),
            _ => ("General", 30000.0)
        };
        Student student = new Student(name, age, course, fee);
        Console.Write("\nNeed hostel? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() == "y")
        {
            Console.WriteLine("\n--- Hostel Fees ---\n1. AC (Single): $20000 | 2. Non-AC (Shared): $10000");
            Console.Write("Enter choice (1-2): ");
            switch (Console.ReadLine())
            {
                case "1": student.OptForHostel("AC (Single)", 20000); break;
                case "2": student.OptForHostel("Non-AC (Shared)", 10000); break;
                default: Console.WriteLine("Invalid choice. Proceeding without hostel."); break;
            }
        }
        student.DisplayDetails();
    }
}
