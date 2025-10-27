using System;   // Importing the System namespace to use built-in classes like Console

// Define an interface named IQuittable
// Interfaces are contracts that specify what methods a class must implement.
public interface IQuittable
{
    // Declare a void method named Quit() — no implementation here.
    // Any class implementing this interface must define what Quit() does.
    void Quit();
}

// Define an Employee class
// The Employee class implements the IQuittable interface, meaning it must include the Quit() method.
public class Employee : IQuittable
{
    // Properties of the Employee class to store employee details
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // Implement the Quit() method from IQuittable
    // This method will display a message when an employee "quits"
    public void Quit()
    {
        Console.WriteLine($"{FirstName} {LastName} has quit the job. Best wishes!");
    }
}

// Main Program class that runs when the console app starts
class Program
{
    // Main() method — entry point of the console application
    static void Main(string[] args)
    {
        // Create an instance of Employee and assign values to its properties
        Employee employee = new Employee()
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe"
        };

        // Use polymorphism here:
        // We create an object of type IQuittable, but it references an Employee instance.
        // This is possible because Employee implements IQuittable.
        IQuittable quittableEmployee = employee;

        // Call the Quit() method through the IQuittable interface.
        // This will execute the Employee class’s implementation of Quit().
        quittableEmployee.Quit();

        // Wait for user input before closing, so the console doesn’t close immediately.
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
