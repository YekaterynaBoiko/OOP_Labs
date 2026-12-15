using System.Collections.Generic;
using System;

namespace Lab45_48_Task4
{
    /// <summary>
    /// Гра, у якій щури атакують гравця.
    /// </summary>
    public class Game : ISubject
    {
        private readonly List<IObserver> _rats = new();
        public int RatCount;

        public void AddObserver(IObserver rat)
        {
            _rats.Add(rat);
            SetRatCount(_rats.Count);
        }

        public void RemoveObserver(IObserver rat)
        {
            if (_rats.Remove(rat))
                SetRatCount(_rats.Count);
        }

        public void NotifyObservers() 
        {
            foreach (Rat rat in _rats)
                rat.Attack = _rats.Count;
        }

        public void SetRatCount(int ratCount)
        {
            RatCount = ratCount;
            Console.WriteLine($"Кількість щурів: {RatCount} ");
            NotifyObservers();
        }
    }
}
