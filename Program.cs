using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SA_CLASSES_AND_OBJECTS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //input
            int decision;
            string initials,bankAcc;
            double Amt, AmtLeft;



         Demo dm=new Demo();//creating an instance of a demo class(instatiation)!!

            //assigning values to class variables
            dm.name = "BMW";
            dm.model = "2019";
            dm.price = 305000;
            dm.colour = "white";
            long price = dm.price;

            //output
            Console.WriteLine("AUTO TRADER AVAILABLE SECOND HAND CARS");
            Console.WriteLine("\nname: "+dm.name);
            Console.WriteLine("model: " + dm.model);
            Console.WriteLine("price:R " + dm.price);
            Console.WriteLine("colour: " + dm.colour);
            Console.WriteLine("\n");



            Demo dm1 = new Demo();//instatiation

            //assigning values to class variables
            dm1.name = "Porche";
            dm1.model = "2022";
            dm1.price = 3500000;
            dm1.colour = "Red";
            long price1 = dm1.price;

            // Console.WriteLine("AUTO TRADER AVAILABLE SECOND HAND CARS");
            Console.WriteLine("\nname: " + dm1.name);
            Console.WriteLine("model: " + dm1.model);
            Console.WriteLine("price:R " + dm1.price);
            Console.WriteLine("colour: " + dm1.colour);


            Console.Write("\nselect 1 if you want car 1 and 2 if you want car 2:");
            decision = int.Parse(Console.ReadLine());

            if(decision==1)
            {
                Console.Write("\n Enter Your Initials:");
                initials = Console.ReadLine();
                Console.Write("\nEnter Bank Account:");
                bankAcc = Console.ReadLine();
                Console.Write("\nAmount to deposit:");
                Amt = double.Parse(Console.ReadLine());
                AmtLeft = price - Amt;
                Console.WriteLine(initials+" The Amount left to pay:" + AmtLeft.ToString("C"));
            }
            else  
            {
                Console.Write("\n Enter Your Initials:");
                initials = Console.ReadLine();
                Console.Write("\nEnter Bank Account:");
                bankAcc = Console.ReadLine();
                Console.Write("\nAmount to deposit:");
                Amt = double.Parse(Console.ReadLine());
                AmtLeft = price1 - Amt;
                Console.WriteLine(initials+" The Amount left to pay:" + AmtLeft.ToString("C"));
            }

            Console.ReadKey();




        }
    }
}
