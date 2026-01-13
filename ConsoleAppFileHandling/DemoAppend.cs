using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppFileHandling
{
    public class DemoAppend
    {
        //append
        public static void Main(string[] args)
        {
            //append -- write the file exclsive lock)
            string filepath = "books.txt";

            //Open file in a append mode write,share - none
            using (FileStream fileStream = new FileStream(filepath,
                FileMode.Append, FileAccess.Write, FileShare.None))
            {
                using (StreamWriter writer = new StreamWriter(fileStream))
                {
                    writer.WriteLine("New data appended at " + DateTime.Now);
                }
            }
            Console.WriteLine("data appended to the file");

            //read from the file (shared lock0
            using (FileStream fileStream = new FileStream(filepath,
                FileMode.Open, FileAccess.Read, FileShare.None)) 
            
            {
                using (StreamReader reader = new StreamReader(fileStream))
                {
                    Console.WriteLine(reader.ReadToEnd());

                }
                Console.ReadKey();
            
            }
        }
    }
}
