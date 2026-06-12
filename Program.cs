

namespace practice
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter age of user 1");
            int age1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter age of user 2");
            int age2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter age of user 3");
            int age3 = Convert.ToInt32(Console.ReadLine());
            //if (age1 <= age2 && age1 <= age3)
            //{
            //    Console.WriteLine("user1 is younger: age = "+age1);
            //}
            //else if (age2 <= age3 && age2 <= age1)
            //{
            //    Console.WriteLine("user2 is younger: age = "+age2);
            //}
            //else
            //{
            //    Console.WriteLine("user3 is younger: age = "+age3);
            //}

            //if (age1 >= age2 && age1 >= age3)
            //{
            //    Console.WriteLine("user1 is older: age = "+age1);
            //}
            //else if (age2 >= age3 && age2 >= age1)
            //{
            //    Console.WriteLine("user2 is older: age = "+age2);
            //}
            //else
            //{
            //    Console.WriteLine("user3 is older: age = "+age3);
            //}
            int oldest = Math.Max(age1, Math.Max(age2, age3));
            int yougest = Math.Min(age1, Math.Min(age2, age3));
            int middle = (((age1 + age2 + age3) - yougest) - oldest);
            Console.WriteLine("oldest age is: " + oldest);
            Console.WriteLine("middle age is: " + middle);
            Console.WriteLine("youngest age is: " + yougest);

            if (age1 > age2 && age1 > age3)
            {
                if (age2 > age3)
                {
                    Console.WriteLine(age1 + "  is older, " + age2 + " is middle " + age3 + " is younger");
                }
            }
            else if (age2 > age1 && age2 > age3)
            {
                if (age1 > age3)
                {
                    Console.WriteLine(age2 + "  is older, " + age1 + " is middle " + age3 + " is younger");
                }
            }
            else
            {
                if (age2 > age1)
                {
                    Console.WriteLine(age3 + "  is older, " + age2 + " is middle " + age1 + " is younger");
                }
            }

        }
    }
}
