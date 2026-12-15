using System;

namespace Lab45_48_Task1
{
    /// <summary>
    /// Кодовий замок, який відчиняється лише після введення правильної комбінації цифр.
    /// </summary>
    public class CombinationLock
    {
        private readonly int[] _combination;
        private LockState _state;
        private int _currentIndex = 0; 
        /// <summary>
        /// Створює замок із заданою комбінацією.
        /// </summary>
        /// <param name="combination">Правильна послідовність цифр.</param>
        public CombinationLock(int[] combination)
        {
            _combination = combination;
            SetState(new LockedState());
        }

        public void SetState(LockState lockState)
        {
            _state = lockState;
            _state.SetCombinationLock(this);
        }

        // це значення потрібно змінювати під час введення цифр
        /// <summary>
        /// Те, що показує екран замка.
        /// </summary>
        public string Status => _state.Status;

        /// <summary>
        /// Обробляє введення однієї цифри.
        /// </summary>
        /// <param name="digit">Введена цифра.</param>
        public void EnterDigit(int digit)
        {
            _state.EnterDigit(digit);
        }

        public int GetExpectedDigit() => _combination[_currentIndex];

        public void NextDigit()
        {
            _currentIndex++;
        }

        public bool IsCombinationComplete() => _currentIndex == _combination.Length;
    }
}
