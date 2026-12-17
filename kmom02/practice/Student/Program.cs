using StudentProject;

Student student1 = new Student("Alice", "Computer Science", 22);
Student student2 = new Student("Bob", "Katt theory", 44);
Student student3 = new Student("Maja", "IT", 33);

Console.WriteLine(student1.GetName() + " - " + student1.GetProgram());
Console.WriteLine(student2.GetName() + " - " + student2.GetProgram());
Console.WriteLine(student3.GetName() + " - " + student3.GetProgram());

double averageAge = (student1.GetAge() + student2.GetAge() + student3.GetAge()) / 3;
Console.WriteLine($"The average age betwen the students is {averageAge:F1} years.");
