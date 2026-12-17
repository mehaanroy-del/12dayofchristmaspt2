namespace TwelveDaysTask
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hello, World!");

            Console.WriteLine("Which activity do you want to do? /n Type 1 for The Days Of Christmas Song /n Type 2 for THe Game");
            string Activity = Console.ReadLine();

            if (Activity == ("1"))
            {
                Song();
            }
            else if (Activity == ("2"))
            {
                Game();
            }
            static void Song()
            {
                string[] gifts = { "partridge in a pear tree", "turtle doves", "French hens", "calling birds", "gold rings", "geese a-laying", "swans a-swimming", "maids a-milking", "ladies dancing", "lords a-leaping", "pipers piping", "drummers drumming" };
                int day = 13;
                string suffix = "th";
                if (day == 1)
                {
                    suffix = "st";
                }
                else if (day == 2)
                {
                    suffix = "nd";
                }
                else if (day == 3)
                {
                    suffix = "rd";
                }
                while (day > 12)
                {
                    Console.WriteLine("What day of christmas is it");
                    day = Convert.ToInt32(Console.ReadLine());
                    if (day > 12) ;
                    {
                        Console.WriteLine("That's not a day of christmas you fool");
                    }
                }



                Console.WriteLine($"On the {day}{suffix} day of Christmas my true love sent to me {day} {gifts[day - 1]}");
                Console.WriteLine($"On the {day}{suffix} day of Christmas my true love sent to me:");
                for (int i = day; i > 0; i = i - 1)
                {
                    if (i == 1)
                    {
                        Console.WriteLine(("And a") + " " + (gifts[i - 1] + "!!"));
                    }
                    else
                    {
                        Console.WriteLine((i) + " " + (gifts[i - 1]));
                    }
                }

                Console.WriteLine("Here's the full song!");

                for (int day2 = 12; day2 > 0; day2 = day2 - 1)
                {
                    if (day2 == 1)
                    {
                        suffix = "st";
                    }
                    else if (day2 == 2)
                    {
                        suffix = "nd";
                    }
                    else if (day2 == 3)
                    {
                        suffix = "rd";
                    }

                    Console.WriteLine($"On the {day2}{suffix} day of Christmas my true love sent to me:");
                    for (int i = day2; i > 0; i = i - 1)
                    {
                        if (i == 1)
                        {
                            Console.WriteLine(("And a") + " " + (gifts[i - 1] + "!!"));
                        }
                        else
                        {
                            Console.WriteLine((i) + " " + (gifts[i - 1]));
                        }
                    }
                }
            }


            static void Game()
            {


            }
        }
    }
}
