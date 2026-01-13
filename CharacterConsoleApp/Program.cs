using System.Text;

namespace CharacterConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "sample.txt";

            //Create file and write text if it doesn't exist
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "HelloWorldFromCSharp");
                Console.WriteLine("File created and text written");
            }

            //Read characters starting from 3rd character
            using (StreamReader reader = new StreamReader(filePath))
            {
           // Move to 3rd character 
                reader.BaseStream.Seek(2, SeekOrigin.Begin);
                reader.DiscardBufferedData();

                char[] buffer = new char[5];
                int charsRead = reader.Read(buffer, 0, 5);

                Console.WriteLine("Characters read:");
                Console.WriteLine(new string(buffer, 0, charsRead));
            }

            Console.ReadKey();
        }
    }
}