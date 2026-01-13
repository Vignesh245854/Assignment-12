namespace curriculumVita
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            string folderPath = "CV_Folder";

            // Create folder if not exists
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // Sample data normally from application entities
            string[] names = { "arun", "Mathan", "David billa" };
            string[] locations = { "Chennai", "trivandrum", "malaysia" };

            for (int i = 0; i < names.Length; i++)
            {
                string fileName = names[i] + "_" + locations[i] + ".txt";//assiging the name given to the
                string fullPath = Path.Combine(folderPath, fileName);

                string content ="Curriculum Vita\n" +"Name: " + names[i] + "\n" +"Location: " + locations[i] + "\n" +"Qualification: B.E\n" +"Experience: 0 Years";

                File.WriteAllText(fullPath, content);
            }


            Console.ReadKey();



        }

    }
}