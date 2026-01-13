namespace ConsoleAppFileHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //1-defining a file
           string filepath = "book.txt";
            //2-check if the file exists
            if (File.Exists(filepath))//false
            {
                ///create the file if it doesnt exist
                FileStream fs = File.Create(filepath);
                fs.Close();
                Console.WriteLine("File created");

            }

            //3-write string data into the file
            string[] contents = { "Faith info tech", "god bless you " };
            File.WriteAllLines(filepath, contents);
            Console.WriteLine("Data written to the file");

            //4 - Read data from the fle as astring
            string filecontent = File.ReadAllText(filepath);
            Console.WriteLine(filecontent);

            

            Console.ReadKey();
        }
    }
}
