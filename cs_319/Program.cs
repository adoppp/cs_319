// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Customer newCustomer = new Customer("Daniil", "Cheban");

Console.WriteLine(newCustomer.fullName());

class Customer
{
    public Customer(string firstName, string lastName)
    {
        this.firstName = firstName;
        this.lastName = lastName;
    }
    public string firstName { get; set; }
    public string lastName { get; set; }

    public string fullName()
    {
        return "Hello, " + firstName + " " + lastName;
    }
}