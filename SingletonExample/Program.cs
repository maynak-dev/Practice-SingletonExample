using SingletonExample;

internal class Program
{
    private static void Main(string[] args)
    {
       /* MyClass mc = new MyClass(); *///This error due to private constructor in sealed MyClass
        MyClass obj = MyClass.GetInstance();
        MyClass obj1 = MyClass.GetInstance();
        MyClass obj2 = MyClass.GetInstance();
        if (obj == obj1 && obj1 == obj2)
        {
            Console.WriteLine("Same instance");
        }
        else
        {
            Console.WriteLine("Different instance");
        }
    }
}