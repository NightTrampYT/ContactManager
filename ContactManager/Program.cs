using System.Text.Json.Nodes;
using Newtonsoft;
using Newtonsoft.Json;

namespace ContactManager
{
    public class ContactList : List<Contact>
    {
        public void AddContact(int id, string firstName, string lastName, string email, string phone)
        {
            this.Add(new Contact(id, firstName, lastName, email, phone));
            Console.WriteLine($"Добавлен контакт {firstName} ({phone})");
        }
    }
    public class Program
    {
        public static void PrintContacts(List<Contact> contacts)
        {
            foreach (var contact in contacts)
            {
                Console.WriteLine($"{contact.Id}. {contact.FirstName} {contact.LastName} ({contact.Phone}, {contact.Email})");
            }
        }
        
        public static void Main(string[] args)
        {
            ContactList contacts = new ContactList();
            int nextID = 0;
            try
            {
                string json_file = File.ReadAllText("../../../contacts.json");
                contacts = JsonConvert.DeserializeObject<ContactList>(json_file);
                if (contacts == null)
                {
                    Console.WriteLine("Список контактов пуст!");
                    contacts = new ContactList();
                }
                else
                {
                    Console.WriteLine($"Загружено {contacts.Count} контактов");
                    nextID = contacts.Max(contact => contact.Id) + 1;
                    PrintContacts(contacts);
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("Файл не найден, создаю новый...");
                File.Create("../../../contacts.json").Close();
            }

            Console.WriteLine("\n--- Ищем контакт по имени \"Иван Иванович\" ---");
            List<Contact> foundContacts = contacts.Where(contact => contact.FirstName == "Иван" && contact.LastName == "Иванович").ToList();
            foreach (var contact in foundContacts)
            {
                Console.WriteLine($"Найден: {contact.FirstName} {contact.LastName}, Телефон: {contact.Phone}, Почта: {contact.Email}");
            }

            Console.WriteLine("\n--- Добавляем новые контакты ---");
            contacts.AddContact(nextID, "Пётр", "Петрович", "petr@nail.ru", "+79112223344");
            nextID++;
            contacts.AddContact(nextID, "Иван", "Иванович", "ivan@nail.ru", "+79223334455");
            
            Console.WriteLine("\n--- Весь список контактов ---");
            PrintContacts(contacts);
            
            Console.WriteLine("Сохраняю контакты в contacts.json");
            File.WriteAllText("../../../contacts.json", JsonConvert.SerializeObject(contacts));
        }
    }
}