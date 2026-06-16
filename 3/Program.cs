namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread[] tids = new Thread[3];

            for(int i = 0; i < tids.Length; i++)
            {
                tids[0] = new Thread(new ThreadStart(Print.printNum));
                tids[0].Name = "執行序" + i + ":";
            }

            foreach (Thread t in tids)
            {
                t.Start();
            }

            Console.WriteLine(Print.str);
        }
    }
}
