using System.Xml.Linq;

namespace vending
{
    public class HotDrink : Product
    {
        public HotDrink(string name, int price) : base(name, price)
        {
        }

        public override string Use()
        {
            return $"du kosimerar {Name}.";
        }
    }
}