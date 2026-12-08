public class program
{
    public static void Main(string[] args)
    {
        IAnimal animal=new Cat();
        animal.MakeSound();

        IAnimal animal1=new Dog();
        animal1.MakeSound();
    }
}