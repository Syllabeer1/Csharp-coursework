using System.Runtime.InteropServices;

namespace Education;

public class Course
{
    private string _code;

    private string _name;

    private double _points;

    private double INCOME_PASSED_YEAR = 58400;

    private double POINTS_PER_YEAR = 60;

    // Konstruktorer 

    public Course(string code, string name, double points)
    {
        this._code = code;
        this._name = name;
        this._points = points;
    }


    // Getmetod eller getter

    public string GetCode()
    {
        return this._code;
    }

    // Setmetoder eller setter

    public void SetName(string newName)
    {
        this._name = newName;
    }

    public string Information()
    {
        return $"Kursen {this._code} {this._name} {this._points}";
        
    }

    public double GetCourseIncome (int noOfPassedStudents)
    {
        double yearIncome = noOfPassedStudents * this._points * INCOME_PASSED_YEAR;

        return yearIncome / POINTS_PER_YEAR;
    }
}