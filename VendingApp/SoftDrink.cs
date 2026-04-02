using System.Xml.Linq;

namespace vending
{
    public class SoftDrink : Product
    {
        public SoftDrink(string name, int price) : base(name, price)
        {
        }

        public override string Use()
        {
            return $"du konsimerar {Name}";
        }
    }
}