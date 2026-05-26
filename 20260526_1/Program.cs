namespace _20260526_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IName p1 = new Person();
            Console.WriteLine(p1.GetName());
            
            IData d1 = new Person();
            Console.WriteLine(d1.GetData());

            IGroup g1 = new Person();
            Console.WriteLine(g1.GetGroup());
        }
    }
}
