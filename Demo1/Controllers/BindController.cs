using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    public class BindController : Controller
    {
        // URL: /Bind/TestPrimitive?name=John&age=30
        /*
         <form method="get" action="/Bind/TestPrimitive">
            <input type="text" name="name" />
            <input type="number" name="age" />
            <button type="submit">Submit</button>
         </form>
         */
        // URL: /Bind/TestPrimitive?name=John&age=30&id=5 (when id is not in route value)
        // URL: /Bind/TestPrimitive/5?name=John&age=30 (when id is in route value)
        // URL: /Bind/TestPrimitive?name=John&age=30&id=5&color=red&color=blue (color blue is ignored if it is not an array)
        // URL: /Bind/TestPrimitive?name=John&age=30&id=5&color[1]=red&color[0]=blue
        public IActionResult TestPrimitive(string name, int age, int id, string[] color)
        {
            return Content($"Name:{name}, Age:{age}, Id:{id}, Colors:{string.Join(",", color)}");
        }
        // Bind Collection
        // URL: /Bind/TestDic?scores[math]=90&scores[english]=85&scores[science]=95
        public IActionResult TestDic(Dictionary<string, int> scores)
        {
            var result = string.Join(", ", scores.Select(kv => $"{kv.Key}:{kv.Value}"));
            return Content($"Scores: {result}");
        }
        // Bind Object
        // URL: /Bind/TestObject?person.Name=John&person.Age=30
        // or /Bind/TestObject?Name=John&Age=30
        public IActionResult TestObject(Person person)
        {
            return Content($"Name:{person.Name}, Age:{person.Age}");
        }

        // Bind Complex Object
        // URL: /Bind/TestComplex?person.Name=John&person.Age=30&person.Address.Street=123+Main+St&person.Address.City=New+York
        public IActionResult TestComplex(Person person)
        {
            return Content($"Name:{person.Name}, Age:{person.Age}, Street:{person.Address.Street}, City:{person.Address.City}");
        }
        public class Person
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public Address Address { get; set; }
        }
        public class Address
        {
            public string Street { get; set; }
            public string City { get; set; }
        }
    }
}
