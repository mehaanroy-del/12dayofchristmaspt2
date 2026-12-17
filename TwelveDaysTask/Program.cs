namespace TwelveDaysTask
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hello, World!");
            string[] gifts = { "partridge in a pear tree", "turtle doves", "French hens", "calling birds", "gold rings", "geese a-laying", "swans a-swimming", "maids a-milking", "ladies dancing", "lords a-leaping", "pipers piping", "drummers drumming" };
            Console.WriteLine("What day of christmas is it");
            int day = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"On the {day}rd day of Christmas my true love sent to me {day} {gifts[day - 1]}");
            Console.WriteLine($"On the {day}rd day of Christmas my true love sent to me:");
            for (int i = 0; i < day; i++)
            {
                Console.WriteLine($"On the {i + 1}rd day of Christmas my true love sent to me {i + 1} {gifts[0 + i]}");
                for (int j = 0; j < day; j++)
                {
                    Console.WriteLine((day) + (gifts[day - 1]));

                }
            }

            //Console.WriteLine("The whole song goes like this");
            //for (int i = 0; i < day; i++)
            //{
            //    for (int j = 0; j < day; j++)
            //    {
            //        Console.WriteLine($"On the {i + 1}rd day of Christmas my true love sent to me {i + 1} {gifts[0 + i]}");
            //    }
            //}

        }
    }
}
