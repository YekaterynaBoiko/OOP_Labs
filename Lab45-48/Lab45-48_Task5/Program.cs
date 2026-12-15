using System;
using System.Text;

namespace Lab45_48_Task5
{
    /// <summary>
    /// Головний клас програми: накладає фільтри на фото, знімає їх і перевіряє результат.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входу: накладає й знімає фільтри та після кожного кроку перевіряє фото.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Фільтри, які пропонує застосунок.
            InstagramFilter juno = new InstagramFilter("Juno", new ContrastEffect(15), new WarmthEffect(10));
            InstagramFilter lark = new InstagramFilter("Lark", new ContrastEffect(5), new WarmthEffect(-10));

            // Власний фільтр: користувач сам покрутив повзунки (контраст -5, теплота +20).
            InstagramFilter mine = new InstagramFilter("Мій фільтр", new ContrastEffect(-5), new WarmthEffect(20));

            UserPhoto selfie = new UserPhoto();
            juno.PutOn(selfie);
            bool junoOn = Show($"На селфі наклали {juno.Name}", selfie) && Is(selfie, 15, 10);
            juno.TakeOff(selfie);
            bool junoOff = Show($"Із селфі зняли {juno.Name}", selfie) && Is(selfie, 0, 0);

            UserPhoto portrait = new UserPhoto();
            juno.PutOn(portrait);
            lark.PutOn(portrait);
            bool both = Show($"На портрет наклали {juno.Name}, а потім {lark.Name}", portrait)
                && Is(portrait, 20, 0);
            juno.TakeOff(portrait);
            bool larkLeft = Show($"Із портрета зняли {juno.Name}", portrait)
                && Is(portrait, 5, -10);
            lark.TakeOff(portrait);
            bool bothOff = Show($"Із портрета зняли {lark.Name}", portrait) && Is(portrait, 0, 0);

            // Пейзаж користувач уже підправив вручну, ще до фільтрів.
            UserPhoto beach = new UserPhoto();
            UserPhoto landscape = new UserPhoto { Contrast = 30, Warmth = -5 };
            juno.PutOn(beach);
            juno.PutOn(landscape);
            Show($"На пляж наклали {juno.Name}", beach);
            Show($"На пейзаж наклали {juno.Name}", landscape);
            juno.TakeOff(beach);
            bool firstOff = Show($"Із пляжу зняли {juno.Name}", beach)
                && Show("    а пейзаж", landscape)
                && Is(beach, 0, 0) && Is(landscape, 45, 5);
            juno.TakeOff(landscape);
            bool secondOff = Show($"Із пейзажу теж зняли {juno.Name}", landscape)
                && Is(landscape, 30, -5);

            UserPhoto puppy = new UserPhoto();
            mine.PutOn(puppy);
            bool mineOn = Show($"На фото цуценяти наклали «{mine.Name}»", puppy)
                && Is(puppy, -5, 20);
            mine.TakeOff(puppy);
            bool mineOff = Show($"Із фото цуценяти зняли «{mine.Name}»", puppy)
                && Is(puppy, 0, 0);

            Console.WriteLine();
            Check("Juno: контраст 15, теплота 10", junoOn);
            Check("Після зняття Juno фото таке, як до фільтра", junoOff);
            Check("Juno і Lark разом: ефекти додаються", both);
            Check("Після зняття Juno ефекти Lark лишаються", larkLeft);
            Check("Після зняття обох фільтрів фото таке, як до них", bothOff);
            Check("Один фільтр на двох фото: зняття з одного не чіпає інше", firstOff);
            Check("Фільтр знімається з уже підправленого вручну фото", secondOff);
            Check("Власний фільтр користувача накладається й знімається", mineOn && mineOff);
        }

        /// <summary>
        /// Виводить налаштування фото.
        /// </summary>
        /// <param name="title">Що щойно сталося.</param>
        /// <param name="photo">Фото, налаштування якого треба показати.</param>
        /// <returns>Завжди <c>true</c>, щоб виклик можна було поєднувати з перевіркою.</returns>
        private static bool Show(string title, UserPhoto photo)
        {
            Console.WriteLine($"{title}: контраст {photo.Contrast}, теплота {photo.Warmth}");
            return true;
        }

        /// <summary>
        /// Перевіряє налаштування фото.
        /// </summary>
        /// <param name="photo">Фото.</param>
        /// <param name="contrast">Очікуваний контраст.</param>
        /// <param name="warmth">Очікувана теплота.</param>
        /// <returns><c>true</c>, якщо обидва налаштування збігаються з очікуваними.</returns>
        private static bool Is(UserPhoto photo, int contrast, int warmth)
        {
            return photo.Contrast == contrast && photo.Warmth == warmth;
        }

        /// <summary>
        /// Виводить результат однієї перевірки.
        /// </summary>
        /// <param name="title">Назва перевірки.</param>
        /// <param name="passed">Чи пройдено перевірку.</param>
        private static void Check(string title, bool passed)
        {
            Console.WriteLine(passed ? $"[ПРОЙДЕНО] {title}" : $"[НЕ ПРОЙДЕНО] {title}");
        }
    }
}
