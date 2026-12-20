using Zinema.Domain.Enums;

namespace Zinema.Domain
{
    public class Customer
    {
        private readonly int _idCounter = 1;
        private static int Id;
        public readonly int Age;

        public Customer(int age)
        {
            Id = _idCounter++;
            Age = age;
        }
    }
}
