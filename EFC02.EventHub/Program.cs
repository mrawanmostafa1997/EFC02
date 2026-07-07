namespace EFC02.EventHub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var db = new AppDbContext();
            db.Database.EnsureCreated();
            db.SaveChanges();
        }
    }
}
