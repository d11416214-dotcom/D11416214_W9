namespace D11416214_W9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IName n1 = new Person();
            Console.WriteLine(n1.GetData());
            Console.WriteLine(n1.GetName());
            
            
        }
    }
}
