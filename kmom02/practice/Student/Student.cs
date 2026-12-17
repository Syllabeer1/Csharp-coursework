namespace StudentProject;

public class Student
{
    public const int LIMIT_LEGAL_AGE = 18;
    private string _name;
    private string _program;
    private int _age;

    public Student(string name, string program, int age)
    {
        this._name = name;
        this._program = program;
        this.SetAge(age);
    }

    public Student(string name)
    {
        this._name = name;
        this._program = "";
        this._age = 0;

    }

    public string GetName()
    {
        return this._name;
    }

    public string GetProgram()
    {
        return this._program;

    }
    public int GetAge()
    {
        return this._age;
    }

    public void SetAge(int age)
    {
        if (age < 0)
        {
            this._age = 0;

        }

        else

        {
            this._age = age;
        }
    }

    public bool isLegalAge()
    {
        return this._age >= LIMIT_LEGAL_AGE;
    }
}