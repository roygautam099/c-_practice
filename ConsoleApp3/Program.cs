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


        }
    }
}
