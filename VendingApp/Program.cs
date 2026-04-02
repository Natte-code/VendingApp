using System;
using System.Collections.Generic;


namespace vending
{





    //Main
    class Program
    {
        static void Main(string[] args)
        {
            VendingMachine vm = new VendingMachine();

            Console.WriteLine("Välkommen till denna vending machine");

            bool running = true;

            while (running)
            {
                Console.WriteLine($"\nPengar insatta: {vm.MoneyPool} kr");
                Console.WriteLine("1. Lägg in pengar");
                Console.WriteLine("2. Visa produkter");
                Console.WriteLine("3. Köp produkt");
                Console.WriteLine("4. Avsluta transaktion (och få ut rest)");
                Console.WriteLine("5. Avsluta programmet");
                Console.Write("Välj (1-5): ");

                //kanske lite overkill men jag vill testa om detta funkar, ska nullify null input och be användaren skriva igen.
                string choice;
                do //inte säker om detta är rätt sätt att göra det. men vi testar oss fram
                {
                    choice = Console.ReadLine(); //jag är så jävla klantig. glömde anroppa readline med () smh.



                    if (string.IsNullOrWhiteSpace(choice)) //för att ge användaren feedback
                    {
                        Console.WriteLine("Ogiltig input, försök igen.");
                    }
                }
                while (string.IsNullOrWhiteSpace(choice));



                switch (choice)
                {
                    case "1": //lägg in belopp på saldo
                        Console.WriteLine("ange belopp du vill lägga in enligt alternativen: [5, 10, 20, 50 eller 100 kr]: ");
                        if (int.TryParse(Console.ReadLine(), out int amount)) //ska vara helt ärligt fattar inte helt vad out gör. men om jag fattar reltaivt korrekt så är det parsing
                            vm.InsertMoney(amount);
                        else
                            Console.WriteLine("Ogiltigt svar"); //här får vi kolla om koden breakar eller om vi kan loopa, frågan är om det blir för komplexd
                        break;

                    case "2": //visa produkt
                        vm.ShowProducts();
                        break;

                    case "3": //välj produkt
                        vm.ShowProducts();
                        Console.WriteLine("Ange produ´kt nummer: ");
                        if (int.TryParse(Console.ReadLine(), out int num)) //okej tror typ att jag fattar, den får ut rätt typ när den läser, den parsear infon till en int.
                            vm.Purchase(num);
                        else
                            Console.WriteLine("ogiltligt tal");
                        break;

                    case "4": //avsluta köp
                        vm.EndTransaction();
                        break;

                    case "5": //köp genomfört
                        vm.EndTransaction();
                        running = false;
                        Console.WriteLine("Köp genomfört. Stänger av.");
                        break;


                    default:
                        Console.WriteLine("oglitligt val, försök igen, välj ett nummer");
                        break;

                }

                if (running)
                {
                    Console.WriteLine("\ntryck på enter för att fortsätta...");
                    Console.ReadLine();
                    Console.Clear();
                }

            }





        }
    }






    //Vending machine ""backend"" aka logiken

    public class VendingMachine
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public int MoneyPool { get; set; } = 0;


        public VendingMachine() //Constructor
        {
            //läsk / softdrinks
            Products.Add(new SoftDrink("CocaCola", 15));
            Products.Add(new SoftDrink("Sprite", 15));
            Products.Add(new SoftDrink("Fanta", 15));
            Products.Add(new SoftDrink("DrPepper", 25));
            Products.Add(new SoftDrink("Pepsi", 20));


            //varm dryck

            Products.Add(new HotDrink("Kaffe", 10));
            Products.Add(new HotDrink("Te", 15));
            Products.Add(new HotDrink("Varm Choklad", 25));

            // Liquor
            Products.Add(new Liquor("Norrlands guld ", 65));
            Products.Add(new Liquor("Jack Daniels", 70));
            Products.Add(new Liquor("Corona", 55));
            Products.Add(new Liquor("Guinness", 100));

        }





        public void InsertMoney(int amount) //funktionen som sätter in pengar
        {
            int[] valid = { 5, 10, 20, 50, 100 };

            if (Array.Exists(valid, v => v == amount)) //kollar så allt är valid och exsisterar korrekt
            {
                MoneyPool += amount;
                Console.WriteLine($" Du la in {amount} kr. totalt finns på kontot: {MoneyPool} kr.");
            }
            else
            {
                Console.WriteLine("Felaktg insats, endast 5, 10, 20, 50 eller 100 kr accepteras ");
            }
        }




        public void ShowProducts() //loopar igenom produkterna
        {
            Console.WriteLine("Tillgängliga produkter:");

            Console.WriteLine("Läskeblask:");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"{i + 1}. {Products[i].Examine()}");
            }

            Console.WriteLine("varma drickor");
            for (int i = 5; i < 8; i++)
            {
                Console.WriteLine($"{i + 1}. {Products[i].Examine()}");
            }

            Console.WriteLine("Alkohol");
            for (int i = 8; i < Products.Count; i++)   // Resten är Liquor
            {
                Console.WriteLine($"{i + 1}. {Products[i].Examine()}");
            }




        }

        public void Purchase(int productNumber) //köp
        {
            if (productNumber < 1 || productNumber > Products.Count) //produkt nummer
            {
                Console.WriteLine("oglitligt produktnummer");
                return;
            }

            Product product = Products[productNumber - 1]; //skappar produkt nummer

            if (MoneyPool >= product.Price)
            {
                MoneyPool -= product.Price;
                Console.WriteLine($" du köpte: {product.Name}");
                Console.WriteLine(product.Use());
            }
            else
            {
                Console.WriteLine($" ej tillräckligt med pengar. {product.Name} kostar {product.Price} kr. (du har {MoneyPool} kr).");
            }
        }





        public void EndTransaction() //stoppa transaction 
        {
            if (MoneyPool > 0)
            {
                Console.WriteLine($" du får tillbaka {MoneyPool} kr i växel.");
                MoneyPool = 0;
            }
            else
            {
                Console.WriteLine("Inga pengar att returnera.");
            }
        }



    }
}