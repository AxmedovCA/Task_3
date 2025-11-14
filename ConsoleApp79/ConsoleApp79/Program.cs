namespace ConsoleApp79
{
    internal class Program
    {
        //TASK_3
        //public delegate bool ProductFilter(Product product);
        //public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
        //{
        //    List<Product> result = new List<Product>();

        //    foreach (var p in products)
        //    {
        //        if (filter(p))
        //            result.Add(p);
        //    }

        //    return result;
        //}
        static void Main(string[] args)
        {
            //---------------------------------------------------
            //TASK_1
            //List<IPayment> list = new List<IPayment>()
            //{
            //    new CardPayment(12332311),
            //    new CashPayment("azn")
            //};
            //foreach (var p in list) 
            //{
            //    p.Pay(100);
            //    p.GetPaymentInfo();
            //}
            //-------------------------------------------------
            //TASK_2
            //IRepository<Student> student = new InMemoryRepository<Student>();
            //student.Add(new Student { Id = 1, Name = "Rufo" });
            //student.Add(new Student { Id = 2, Name = "Axmed" });

            //var students = student.GetAll();
            //foreach (var i in students)
            //{
            //    Console.WriteLine(i);
            //}
            //----------------------------------------------------------
            //TASK_3
            //List<Product> products = new List<Product>();
            //{
            //    new Product { Name = "Laptop", Price = 1500, Category = "Electronics" };
            //    new Product { Name = "Laptop1", Price = 1500, Category = "Electronics" };
            //}

        }
    }

    //-------------------------------------------------------
    //TASK_1
    //public interface IPayment
    //{
    //    public void Pay(int amount);


    //    public void GetPaymentInfo();

    //}
    //public class CardPayment:IPayment
    //{
    //    public int CardNumber;
    //    public void Pay(int amount)
    //    {
    //        Console.WriteLine($"Pay with card number: {CardNumber}");
    //    }
    //    public CardPayment(int cardNumber)
    //    {
    //        CardNumber = cardNumber;

    //    }
    //    public void GetPaymentInfo() 
    //    {
    //    Console.WriteLine($"Card using card {CardNumber}");
    //    }

    //}
    //public class CashPayment: IPayment 
    //{
    //    public string Currency;

    //    public CashPayment(string currency)
    //    {
    //        Currency = currency;
    //    }
    //    public void Pay(int amount)
    //    {
    //        Console.WriteLine($"Cash payment in {Currency}");
    //    }
    //    public void GetPaymentInfo()
    //    {
    //        Console.WriteLine($"CashPayment in {Currency}");
    //    }
    //}
    //-------------------------------------------------------
    //TASK_2
    //public interface IRepository<T>
    //{
    //    public void Add(T item);
    //    public void Remove(T item);
    //    List<T> GetAll();
    //}
    //public class InMemoryRepository<T> : IRepository<T>
    //{
    //    public List<T> list = new List<T>();
    //    public void Add(T item)
    //    {
    //        list.Add(item);
    //    }
    //    public void Remove(T item)
    //    {
    //        list.Remove(item);
    //    }
    //    public List<T> GetAll()
    //    {
    //        return new List<T>(list);
    //    }
    //}
    //public class Student
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public override string ToString()
    //    {
    //        return $"Id: {Id}, Name: {Name}";
    //    }
    //    }


    
//------------------------------------------------------
    //TASK_3
    public class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public int Price { get; set; }
    }
}

