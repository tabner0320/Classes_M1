namespace Classes_M1;

public interface IBankCustomer
{
    string CustomerId { get; }
    string FirstName { get; set; }
    string LastName { get; set; }

    IReadOnlyList<IBankAccount> Accounts { get; }

    string ReturnFullName();
    void UpdateName(string firstName, string lastName);
    string DisplayCustomerInfo();

    void AddAccount(IBankAccount account);
}