using System.Xml.Linq;

namespace vending
{
    public class Liquor : Product
    {
        public Liquor(string name, int price) : base(name, price)
        {
        }

        public override string Use()
        {
            return $"Du konsimerar {Name}";
        }
    }
}