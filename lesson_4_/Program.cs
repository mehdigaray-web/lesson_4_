//1 и 5
public enum ArticleType
{
    Electronics,
    Grocery,
    Clothing,
    Household
}

public enum ClientType
{
    Regular,
    VIP,
    Wholesale
}

public enum PayType
{
    Cash,
    Card
}

public struct Article
{
    public int ProductCode;
    public string ProductName;
    public decimal Price;
    public ArticleType Type;

    public Article(int productCode, string productName, decimal price, ArticleType type)
    {
        ProductCode = productCode;
        ProductName = productName;
        Price = price;
        Type = type;
    }
}

// 2 и 6

public struct Client
{
    public int ClientCode;
    public string FullName;
    public string Address;
    public string Phone;
    public int OrdersCount;
    public decimal TotalAmount;
    public ClientType Type;

    public Client(int clientCode, string fullName, string address, string phone, int ordersCount, decimal totalAmount, ClientType type)
    {
        ClientCode = clientCode;
        FullName = fullName;
        Address = address;
        Phone = phone;
        OrdersCount = ordersCount;
        TotalAmount = totalAmount;
        Type = type;
    }
}

// 3,4 и 7

public struct RequestItem
{
    public Article Item;
    public int Count;

    public RequestItem(Article item, int count)
    {
        Item = item;
        Count = count;
    }
}

public struct Request
{
    public int OrderCode;
    public Client OrderClient;
    public DateTime OrderDate;
    public RequestItem[] Items;
    public decimal TotalSum;
    public PayType PaymentType;

    public Request(int orderCode, Client orderClient, DateTime orderDate, RequestItem[] items, decimal totalSum, PayType paymentType)
    {
        OrderCode = orderCode;
        OrderClient = orderClient;
        OrderDate = orderDate;
        Items = items;
        TotalSum = totalSum;
        PaymentType = paymentType;
    }
}

//8.
class Student
{
    public string LastName;
    public string FirstName;
    public string MiddleName;
    public string Group;
    public int Age;
    public int[][] Grades;

    public Student(string lastName, string firstName, string middleName, string group, int age)
    {
        LastName = lastName;
        FirstName = firstName;
        MiddleName = middleName;
        Group = group;
        Age = age;

        Grades = new int[3][];
        Grades[0] = new int[4];
        Grades[1] = new int[3];
        Grades[2] = new int[5];
    }

    public void SetGrade(int subject, int index, int value)
    {
        Grades[subject][index] = value;
    }

    public int GetGrade(int subject, int index)
    {
        return Grades[subject][index];
    }

    public double GetAverageGrade(int subject)
    {
        int sum = 0;
        int count = Grades[subject].Length;
        for (int i = 0; i < count; i++)
            sum = sum + Grades[subject][i];

        double average = (double)sum / count;
        return average;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Last name: " + LastName);
        Console.WriteLine("First name: " + FirstName);
        Console.WriteLine("Middle name: " + MiddleName);
        Console.WriteLine("Group: " + Group);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Programming average: " + GetAverageGrade(0));
        Console.WriteLine("Administration average: " + GetAverageGrade(1));
        Console.WriteLine("Design average: " + GetAverageGrade(2));
    }
}
