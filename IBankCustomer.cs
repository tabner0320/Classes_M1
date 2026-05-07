namespace Classes_M1;

public interface IBankCustomer
{
    string CustomerId { get; }
    string FirstName { get; set; }
    string LastName { get; set; }

    string ReturnFullName();
    void UpdateName(string firstName, string lastName);
    string DisplayCustomerInfo();
}