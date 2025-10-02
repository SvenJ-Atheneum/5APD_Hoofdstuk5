namespace BMI_met_IF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Wat is uw lengte in m?");
            double L = double.Parse(Console.ReadLine());
            Console.WriteLine("Wat is je gewicht in kg?");
            double G = double.Parse(Console.ReadLine());

            double bmi = Math.Round(G / (L * L));
            if (bmi < 18.5)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            } 
            else 
                if (bmi < 25)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else 
                    if (bmi < 30)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                    }
                    else 
                        if (bmi < 40)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                        } 
                        else {
                            Console.ForegroundColor = ConsoleColor.Magenta;
                    }

            Console.WriteLine($"Een persoon met een lengte van {L} m en een gewicht van {G} kg heeft een BMI van {bmi}");


        }
    }
}
