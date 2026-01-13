using ConsoleAppFileHandling.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppFileHandling
{
    public class Demmo
    {
        //entry point
        static void Main(string[] args)
        {
            //right click the project and click manageNuGet packaes
            //once it is in managenuget click browseand type it(Newtonsoft.json)
            //and seect the respective packageand relevant version press install
            //check it iin the packages inside the dependencies
            //create a sample objects
            var sampleObject = new Employee
            {
                Name = "Sivin",
                Age = 23,
                City = "Trivandrum"
            };
            //Convert the object into Json Using Newtonsoft.Json
            /*
             * 
            {
                Name = "Sivin",
                Age = 23,
                City = "Trivandrum"
            }
            Serialize Object to JSON
            Employee --->JsonObject
           
             */
            Console.WriteLine("After serialize object to json representation");
            Console.WriteLine(sampleObject);
            Console.WriteLine("\n");
            string jsonObject = JsonConvert.SerializeObject(sampleObject);
            
            //Display the Json
            
            Console.WriteLine("After serialize object to json representation");
            Console.WriteLine(jsonObject);

            //Display Deserialize

            Console.WriteLine("After deserialize json to object representation");
            var sampleEmployee = JsonConvert.DeserializeObject<Employee>(jsonObject);

            //Now you can use the Deserialized object
            Console.WriteLine("Deserialized object:");
            Console.WriteLine(sampleEmployee.Name);
            Console.WriteLine(sampleEmployee.Age);
            Console.WriteLine(sampleEmployee.City);

            Console.ReadKey();
        }
    }
}
