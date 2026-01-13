namespace ConsoleAppProductConvertToCsvFile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "product.csv";//creating an file

            // Product are in  arrays
            int[] pid = { 100, 101, 102, 103, 104, 105, 106, 107, 108, 109 };
            string[] pname = { "Apple","Orange","Banana","Milk","Rice", "Sugar","Tea","Coffee","Bread","Butter" };
            int[] price = { 120, 80, 60, 50, 70, 40, 90, 110, 30, 60 };
            int[] quantity = { 30, 25, 40, 50, 60, 35, 20, 15, 45, 25 };

            using (StreamWriter sw = new StreamWriter(filePath))//usin stream writer
            {
                for (int i = 0; i < 10; i++)//for eac iteration to add things in file 10
                {
                    string line = pid[i] + "," + pname[i] + "," + price[i] + "," + quantity[i];
                    sw.WriteLine(line);//writing aray ddata in the files
                }
            }

            Console.ReadKey();
        }
    }
}