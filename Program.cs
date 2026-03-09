using System.Runtime.Serialization;

namespace Testing_objects_and_file_handeling_with_luke
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question1();
            Question2();
            Question3();
            Question4();
            Question5();    
        }
        public static void Question1()
        {
            ///null constructor 
            Player p1 = new Player();

            p1.Surname = "Smith";
            p1.age = 21;

            Console.WriteLine(p1.ToString());
        }
        public static void Question2()
        {
            Player p2 = new Player("John", "Smith", 21);
            Console.WriteLine(p2.ToString());
        }
        public static void Question3()
        {
            Captain c1 = new Captain("Team A", "Peter", "Smith", 21);
            Console.WriteLine(c1.GetCaptainInfo());
        }
        public static void Question4()
        {
           
            string path = @"../../players.txt";
            StreamWriter sw = new StreamWriter(path);
            string[] playerInfo = { "John Smith, 21","Corhy Probst 18","David the black not so black man 19" };

            for(int i = 0; i < playerInfo.Length; i++)
            {
                sw.WriteLine(playerInfo[i]);
            }
               
            sw.Close();
            
            StreamReader sr = new StreamReader(path);
             string line = sr.ReadLine();
            Console.WriteLine(line);
        }
        public static void Question5()
        {
            string path = @"../../players.txt";
            StreamReader sr = new StreamReader(path);
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
    }
}
