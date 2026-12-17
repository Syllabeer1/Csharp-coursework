using System.Runtime.InteropServices;
using Education;
string name = "Webbprogrammering";

Console.WriteLine(name);

Course course = new Course("DV1670", "python", 7.5F);
Console.WriteLine(course.Information());

Course course2 = new Course("DV2422", "Csharp", 5.5F);
Console.WriteLine(course2.Information());

Console.WriteLine(course.GetCode());

Console.WriteLine($"Kursens inkomst vid 10 studenter: {course.GetCourseIncome(10)}");




