using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab45_48_Task3
{
    /// <summary>
    /// Учасник групового чату.
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Ім'я учасника.
        /// </summary>
        public string Name;

        private ChatRoom _chatRoom;

        ///// <summary>
        ///// Люди, з якими учасник може листуватися.
        ///// </summary>
        //private readonly List<Person> _contacts = new List<Person>();

        /// <summary>
        /// Усі повідомлення, які отримав учасник.
        /// </summary>
        private readonly List<string> _chatLog = new List<string>();

        /// <summary>
        /// Створює учасника з указаним ім'ям.
        /// </summary>
        /// <param name="name">Ім'я учасника.</param>
        public Person(string name) => Name = name;

        /// <summary>
        /// Отримані повідомлення, доступні лише для читання.
        /// </summary>
        public IReadOnlyList<string> ChatLog => _chatLog;

        public void SetRoom(ChatRoom chatRoom)
        {
            _chatRoom = chatRoom;
        }

        ///// <summary>
        ///// Знайомить учасника з іншою людиною, щоб він міг надсилати їй повідомлення.
        ///// </summary>
        ///// <param name="other">Людина, з якою знайомиться учасник.</param>
        //public void Meet(Person other)
        //{
        //    if (!_contacts.Contains(other))
        //    {
        //        _contacts.Add(other);
        //    }
        //}

        /// <summary>
        /// Отримує повідомлення: показує його на екрані й записує в журнал.
        /// </summary>
        /// <param name="sender">Хто надіслав повідомлення.</param>
        /// <param name="message">Текст повідомлення.</param>
        public void Receive(string sender, string message)
        {
            string s = $"{sender}: {message}";
            Console.WriteLine($"[чат: {Name}] {s}");
            _chatLog.Add(s);
        }

        /// <summary>
        /// Надсилає повідомлення всім знайомим.
        /// </summary>
        /// <param name="message">Текст повідомлення.</param>
        public void Say(string message)
        {
            if (_chatRoom != null)
                _chatRoom.SendMessageAll(this.Name, message);
        }

        /// <summary>
        /// Надсилає особисте повідомлення одному знайомому.
        /// </summary>
        /// <param name="who">Ім'я отримувача.</param>
        /// <param name="message">Текст повідомлення.</param>
        public void PrivateMessage(string who, string message)
        {
            if (_chatRoom != null)
                _chatRoom.SendPrivateMessage(this, who, message);
        }
    }
}