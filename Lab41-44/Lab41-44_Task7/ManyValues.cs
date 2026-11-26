using System.Collections.Generic;

namespace Lab41_44_Task7
{
    /// <summary>
    /// Набір значень.
    /// </summary>
    public class ManyValues : IValueContainer
    {
        private List<IValueContainer> _valueContainers = new();

        public void Add(IValueContainer valueContainer)
        {
            _valueContainers.Add(valueContainer);
        }

        public int Sum()
        {
            int total = 0;

            foreach (IValueContainer valueContainer in _valueContainers)
                total += valueContainer.Sum();

            return total;
        }
    }
}