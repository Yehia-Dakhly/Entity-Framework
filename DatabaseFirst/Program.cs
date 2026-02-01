namespace DatabaseFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            /*
              Scaffold-DbContext "Server=JOHN;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -Tables Products, Suppliers, Categories, "Products Above Average Price" -Context DatabaseFirstDbContext -ContextDir Contexts -OutputDir Models -DataAnnotations
                
             */
        }
    }
}
