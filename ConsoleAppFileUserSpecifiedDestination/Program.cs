namespace ConsoleAppFileUserSpecifiedDestination
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //getting fille path as an string
            Console.Write("Enter source file path: ");
            string sourcePath = Console.ReadLine();

            Console.Write("Enter destination path: ");
            string destinationPath = Console.ReadLine();//getting destination as destinationpath string

            if (File.Exists(sourcePath))//check whether filepath exist
            {
                File.Copy(sourcePath, destinationPath, true);//copy new file in the exact destination
                Console.WriteLine("File copied successfully!");
            }
            else
            {
                Console.WriteLine("Source file not found!");
            }
            Console.ReadKey();
        }
    }
}