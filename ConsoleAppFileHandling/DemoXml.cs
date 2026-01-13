using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ConsoleAppFileHandling
{
    public class DemoXml
    {

        public static void Main(string[] args)
        {
            string filePath = "http://www.ecb.int/stats/eurofxref/eurofxref-daily.xml";
            //1-defining a file
            string filepath = "Demo.txt";
            //2-check if the file exists
            if (File.Exists(filepath))//false
            {
                ///create the file if it doesnt exist
                FileStream fs = File.Create(filepath);
                fs.Close();
                Console.WriteLine("File created");

            }

            //step 1 : Create an XMLReader instance
            using (XmlReader reader = XmlReader.Create(filePath))
            {
                //step 2:Read Method
                while (reader.Read())
                {
                    //step 3 : check if the current node is an element
                    if (reader.NodeType==XmlNodeType.Element )
                    {
                        //step 4 : Check if the element is <Cube>
                        if (reader.Name == "Cube")
                        {
                            //check if the <Cube> element has the attribute 'currency'
                            string currency = reader.GetAttribute("currency");
                            //check if the <cube> element has the attribute 'rate
                            string rate = reader.GetAttribute("rate");
                            //steps 5 : print the currency and rate
                            if (!string.IsNullOrEmpty(currency) && !string.IsNullOrEmpty(rate))
                            {

                                Console.WriteLine("Currency:" + currency + ",Rate: "+rate);

                            }
                            //Open file in a append mode write,share - none
                            using (FileStream fileStream = new FileStream(filepath,
                        FileMode.Append, FileAccess.Write, FileShare.None))
                            {
                                using (StreamWriter writer = new StreamWriter(fileStream))
                                {
                                    writer.WriteLine("Currency:" + currency + ",Rate: " + rate);
                                }
                            }
                            //read from the file (shared lock0
                            using (FileStream fileStream = new FileStream(filepath,
                                FileMode.Open, FileAccess.Read, FileShare.None))

                            {
                                using (StreamReader Reader = new StreamReader(fileStream))
                                {
                                    Console.WriteLine(Reader.ReadToEnd());

                                }
                            }

                        }
                    }
                    

                }
             }

                Console.ReadKey();
        }
    }
}
