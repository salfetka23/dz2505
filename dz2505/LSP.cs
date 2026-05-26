public abstract class Bird
{
    public abstract void Move();
}

public interface IFlyingBird
{
    void Fly();
}

public class Sparrow : Bird, IFlyingBird
{
    public override void Move()
    {
        Console.WriteLine("Воробей двигается по земле и летает");
    }

    public void Fly()
    {
        Console.WriteLine("Воробей летит!");
    }
}

public class Ostrich : Bird
{
    public override void Move()
    {
        Console.WriteLine("Страус бегает по земле");
    }
}