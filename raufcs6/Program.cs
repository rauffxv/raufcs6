

using System.Globalization;

namespace raufcs6
{

    class BankCard
    {

        public string? BankName { get; set; }
        public string? UserName { get; set; }
        public string? PAN { get; set; }
        public string? PIN { get; set; }
        public string? CVC { get; set; }
        public string? ExpireDate { get; set; }
        public double Balans { get; set; }

        public string[] Operations { get; set; }

        public BankCard(string? bankName, string? userName, string? pan, string? pin, double balans)
        {
            BankName = bankName;
            UserName = userName;
            PAN = pan;
            PIN = pin;
            Balans = balans;

            Random random = new Random();
            CVC = random.Next(100, 1000).ToString();
            ExpireDate = "06/2028";

            Operations = new string[3];
        }

    }

    class Client
    {

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
        public BankCard Card { get; set; }

        public Client(int ıd, string? name, string? surname, int age, double salary)
        {
            Id = ıd;
            Name = name;
            Surname = surname;
            Age = age;
            Salary = salary;
        }
    }

    class Bank
    {

        public Client[] Clients { get; set; }

        public Bank(Client[] clients)
        {
            Clients = clients;
        }

        public Client showtce(string pin, string pan)
        {
            foreach (var client in Clients)
            {
                if (client != null && client.Card != null)
                {
                    if (pin != null && client.Card.PIN == pin)
                    {
                        return client;
                    }
                    if (pan != null && client.Card.PAN == pan)
                    {
                        return client;
                    }
                }
            }

            return null;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Client[] bank_musterileri = new Client[10000];

            Client c1=new Client(01,"Rauf","Mirabov",20,5350);
            Client c2 = new Client(02, "Nihad", "Mirabov", 18, 4000);

            c1.Card = new BankCard("Kapital Bank", "rauf123", "1111222233334444", "1234", 10000);
            c2.Card = new BankCard("Kapital Bank", "nihad456", "5555666677778888", "5678", 12000);

            bank_musterileri[0] = c1;
            bank_musterileri[1] = c2;

            Bank bank = new Bank(bank_musterileri);

            c1.Card.Operations[0]= "1 gun evvel: Nagd pul cixarilmasi - 20 AZN";
            c1.Card.Operations[1]= "5 gun evvel: Bazarstore Alis-veris - 40 AZN";
            c1.Card.Operations[2]= "10 gun evvel: Kommunal odenis - 15 AZN";

            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("=== ATM ===");
                    Console.Write("PIN daxil edin: ");
                    string pin = Console.ReadLine();

                    Client cari = bank.showtce(pin, null);

                    if (cari == null)
                    {
                        throw new Exception("bu PIN koda aid kart tapilmadi");
                    }

                    bool menyu = true;
                    while (menyu)
                    {
                        Console.Clear();
                        Console.WriteLine($"\n{cari.Name} {cari.Surname} xos gelmisiniz zehmet olmasa asagidakilardan birini secerdiniz:");
                        Console.WriteLine("1. Balans");
                        Console.WriteLine("2. Nagd pul");
                        Console.WriteLine("3. Edilen emeliyyatlarin siyahisi");
                        Console.WriteLine("4. Kartdan karta kocurme");
                        Console.WriteLine("5. Karti cixart (Cixis)");
                        Console.Write("\nSecim: ");
                        string secim = Console.ReadLine();

                        switch (secim)
                        {
                            case "1":
                                Console.WriteLine($"\nCari balansiniz: {cari.Card.Balans} AZN");
                                Console.ReadLine();
                                break;

                            case "2":
                                Console.Clear();
                                Console.WriteLine("1. 10 AZN\n2. 20 AZN\n3. 50 AZN\n4. 100 AZN\n5. Diger");
                                Console.Write("Secim edin: ");
                                string pulSec = Console.ReadLine();

                                double pul = 0;
                                if (pulSec == "1") pul = 10;
                                else if (pulSec == "2") pul = 20;
                                else if (pulSec == "3") pul = 50;
                                else if (pulSec == "4") pul = 100;
                                else if (pulSec == "5")
                                {
                                    Console.Write("Istediyiniz meblegi qeyd edin: ");
                                    double.TryParse(Console.ReadLine(), out pul);
                                }

                                try
                                {
                                    if (pul <= 0)
                                    {
                                        Console.WriteLine("Sehv mebleg!");
                                    }
                                    else if (pul > cari.Card.Balans)
                                    {
                                        throw new Exception("Balansda yeterli qeder mebleg yoxdur");
                                    }
                                    else
                                    {
                                        cari.Card.Balans -= pul;
                                        cari.Card.Operations[0] = $"Indi: Nagd pul cixarilmasi - {pul} AZN";
                                        Console.WriteLine("\nPul cixildi.");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"\nXETA: {ex.Message}");
                                }
                                Console.ReadLine();
                                break;

                            case "3":
                                Console.Clear();
                                Console.WriteLine("1. Son 1 gun\n2. Son 5 gun\n3. Son 10 gun");
                                Console.Write("Secim: ");
                                string gun = Console.ReadLine();

                                Console.WriteLine("\n--- Tapilan Emeliyyatlar ---");
                                if (gun == "1")
                                {
                                    Console.WriteLine(cari.Card.Operations[0]);
                                }
                                else if (gun == "2")
                                {
                                    Console.WriteLine(cari.Card.Operations[0]);
                                    Console.WriteLine(cari.Card.Operations[1]);
                                }
                                else if (gun == "3")
                                {
                                    foreach (var e in cari.Card.Operations)
                                    {
                                        if (e != null) Console.WriteLine(e);
                                    }
                                }
                                Console.ReadLine();
                                break;

                            case "4":
                                Console.Clear();
                                Console.Write("Kocurme etmek istediyiniz kartin PAN kodunu daxil edin: ");
                                string hedefPan = Console.ReadLine();

                                Client hedef = bank.showtce(null, hedefPan);

                                try
                                {
                                    if (hedef == null)
                                    {
                                        throw new Exception("bu PIN koda aid kart tapilmadi");
                                    }
                                    else if (hedef.Card.PAN == cari.Card.PAN)
                                    {
                                        Console.WriteLine("\nOz kartiniza kocurme ede bilmezsiniz!");
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Qebul eden: {hedef.Name} {hedef.Surname}");
                                        Console.Write("Mebleg daxil edin: ");
                                        double kocurmeMeblegi;
                                        double.TryParse(Console.ReadLine(), out kocurmeMeblegi);

                                        if (kocurmeMeblegi <= 0)
                                        {
                                            Console.WriteLine("Sehv mebleg!");
                                        }
                                        else if (kocurmeMeblegi > cari.Card.Balans)
                                        {
                                            throw new Exception("Balansda yeterli qeder mebleg yoxdur");
                                        }
                                        else
                                        {
                                            cari.Card.Balans -= kocurmeMeblegi;
                                            hedef.Card.Balans += kocurmeMeblegi;
                                            cari.Card.Operations[0] = $"Indi: Kartdan karta kocurme - {kocurmeMeblegi} AZN";
                                            Console.WriteLine("\nKocurulme ugurla tamamlandi!");
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"\nXETA: {ex.Message}");
                                }
                                Console.ReadLine();
                                break;

                            case "5":
                                menyu = false;
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n{ex.Message}");
                    Console.ReadLine();
                }
            }
        }
    }
}
