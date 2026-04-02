namespace vending
{
    public abstract class Product
    {
        public string Name { get; set; }
        public int Price { get; set; }

        protected Product(string name, int price)
        {
            Name = name;
            Price = price;
        }

        public virtual string Examine()
        {
            return $"{Name} - {Price} kr";
        }

        public abstract string Use(); //för att använda produkt
    }
}