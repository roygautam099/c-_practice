namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //condition
            var attendence = 70;
            //if (attendence >= 75)
            //{
            //    Console.WriteLine("eligible for exam ");
            //}
            //else
            //{
            //    Console.WriteLine("attendenceis do short to give exam");
            //}

            //ternary short hand for condition

            string status=(attendence >=75)?"eligiable":"not eligiable";
            Console.WriteLine("you are "+status);


            //string interpolation
            var name = "gautam";
            Console.WriteLine($"your name is {name} and your status for exam was {status}");


            //loop 
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"value of i is {i}");
            }

            //while loop
            int j = 0;
            while (j < 3)
            {
                Console.WriteLine($"value of j is {j}");
                j++;
            }

            //for each loop
            string[] names = { "gautam", "sachin", "rahul" };
            foreach (var n in names)
            {
                Console.WriteLine($"value of n is {n}");
            }

            //console input output
            var attempt = 3;
            Start:
            Console.WriteLine("enter your  first name");
            string? inputName = Console.ReadLine();
            
            if(string.IsNullOrEmpty(inputName))
            {
              //  Console.WriteLine("please enter your name");
                attempt--;
                if (attempt == 0)
                {
                    goto attemptcompleted;
                }
                else
                {
                    Console.WriteLine($"your remaining attempt are :{attempt} ");
                    goto Start;
                }
            }
            //Console.WriteLine($"your  firstname is {inputName}");

            //Console.WriteLine("enter your last name ");
            //string? inputlastName = Console.ReadLine();

            //date of birth 
            Console.WriteLine("enter your birth year yyyy");
            int.TryParse(Console.ReadLine(), out int birthYear);

            Console.WriteLine($"your given information are : your name is {inputName}, and  you are roughly { 2026 - birthYear} years old");
            return;


            attemptcompleted:
            Console.WriteLine($"your attemp was exausted please try after some time,thankyou");
            











        }
    }
}
