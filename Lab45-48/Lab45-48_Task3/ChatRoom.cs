using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab45_48_Task3
{
    public class ChatRoom
    {
        private readonly List<Person> _persons = new();

        public void Join(Person person)
        {
            SendMessageAll("Чат", person.Name + " приєднується до чату");

            _persons.Add(person);
            person.SetRoom(this);
        }

        public void SendPrivateMessage(Person sender, string recipientName, string message)
        {
            foreach (Person person in _persons)
            {
                if (person.Name == recipientName)
                {
                    if (person != sender)
                        DeliverMessage(person.Name, sender.Name, message);

                    return;
                }
            }
        }

        public void SendMessageAll(string sender, string message)
        {
            foreach (Person person in _persons)
            {
                if (person.Name != sender)
                    DeliverMessage(person.Name, sender, message);
            }
        }
        private void DeliverMessage(string sender, string recipient, string message)
        {
            foreach (Person person in _persons)
            {
                if (person.Name == recipient)
                    person.Receive(sender, message);
            }
            
        }
    }
}
