// See https://aka.ms/new-console-template for more information

string Rocket =
 "  //\\    \n" +
 " //  \\   \n" +
 "//    \\  \n" +
 "|-----| \n" +
 "|     | \n" +
 "|     | \n" +
 "|_____| \n" +
 " /|||\\ \n" +
 "  ***   \n";

for (int counter = 0; counter <= 10; counter++)
{
    Console.Clear(); 
    Console.WriteLine("the rocket landingg!!");
    Console.WriteLine(counter);
    Console.WriteLine(Rocket);
    Rocket = "\n" + Rocket; 
    Thread.Sleep(1000);
}

Console.WriteLine("wohooo the rocket has landed!");
Console.ReadKey();
