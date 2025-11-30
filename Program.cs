using Newtonsoft.Json;

var person = new Person { Name = "Олена", Age = 25, City = "Київ" };

string json = JsonConvert.SerializeObject(person, Formatting.Indented);
Console.WriteLine(json);

// Десеріалізація з JSON
var deserializedPerson = JsonConvert.DeserializeObject<Person>(json);
Console.WriteLine($"{deserializedPerson?.Name} з {deserializedPerson?.City}");