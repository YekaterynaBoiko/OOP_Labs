using System.Collections.Generic;

namespace Lab45_48_Task5
{
    /// <summary>
    /// Фільтр в Інстаграмі: накладається на фото й знімається з нього.
    /// </summary>
    public class InstagramFilter
    {
        private readonly List<IFilterEffect> _filterEffects = new();

        /// <summary>
        /// Назва фільтра.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Створює фільтр з указаною назвою.
        /// </summary>
        /// <param name="name">Назва фільтра.</param>
        public InstagramFilter(string name, params IFilterEffect[] filterEffects)
        {
            Name = name;
            _filterEffects.AddRange(filterEffects);
        }

        /// <summary>
        /// Накладає фільтр на фото.
        /// </summary>
        /// <param name="photo">Фото, на яке накладається фільтр.</param>
        public void PutOn(UserPhoto photo)
        {
            foreach (IFilterEffect filterEffect in _filterEffects)
                filterEffect.Apply(photo);
        }

        /// <summary>
        /// Знімає фільтр: повертає фото таким, яким воно було до фільтра.
        /// </summary>
        /// <param name="photo">Фото, з якого знімається фільтр.</param>
        public void TakeOff(UserPhoto photo)
        {
            for (int i = _filterEffects.Count - 1; i >= 0; i--)
                _filterEffects[i].Revert(photo);
        }

        ///// <summary>
        ///// Фільтр Juno: додає контрасту й теплоти.
        ///// </summary>
        ///// <param name="photo">Фото, яке змінюється.</param>
        //private void ApplyJuno(UserPhoto photo)
        //{
        //    photo.Contrast += 15;
        //    photo.Warmth += 10;
        //}

        ///// <summary>
        ///// Фільтр Lark: трохи додає контрасту й робить кольори холоднішими.
        ///// </summary>
        ///// <param name="photo">Фото, яке змінюється.</param>
        //private void ApplyLark(UserPhoto photo)
        //{
        //    photo.Contrast += 5;
        //    photo.Warmth -= 10;
        //}
    }
}
