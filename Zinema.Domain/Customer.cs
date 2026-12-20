using Zinema.Domain.Enums;

namespace Zinema.Domain
{
    public class Customer
    {
        private static int _idCounter = 1;
        public int Id;
        public readonly int Age;

        public Customer(int age)
        {
            Id = _idCounter++;
            Age = age;
        }
    }
}
