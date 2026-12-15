using System;
using System.IO;
using System.Text;

namespace Lab45_48_Task6
{
    /// <summary>
    /// Головний клас програми: перевіряє допуск шести студентів до іспиту.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Справжній вивід на екран.
        /// </summary>
        private static TextWriter screen;

        /// <summary>
        /// Те, що деканат вивів під час останньої перевірки.
        /// </summary>
        private static StringWriter heard;

        /// <summary>
        /// Точка входу: перевіряє кожного студента й порівнює рішення з очікуваним.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            screen = Console.Out;

            // Деканат, який вирішує, чи допустити студента до іспиту.
            ExamAdmission admission = new ExamAdmission();

            Student olya = new Student
            {
                Name = "Оля", Paid = true, LabsDone = 5, Attendance = 90,
            };
            Student petro = new Student
            {
                Name = "Петро", Paid = false, LabsDone = 5, Attendance = 90,
            };
            Student marko = new Student
            {
                Name = "Марко", Paid = true, LabsDone = 3, Attendance = 90,
            };
            Student ivan = new Student
            {
                Name = "Іван", Paid = true, LabsDone = 5, Attendance = 40,
            };
            Student sofia = new Student
            {
                Name = "Софія", Paid = true, LabsDone = 5, Attendance = 30, HasCertificate = true,
            };
            Student denys = new Student
            {
                Name = "Денис", Paid = true, LabsDone = 2, Attendance = 30, HasCertificate = true,
            };

            Listen();
            admission.Handle(olya);
            bool olyaOk = Answer(olya) == "Допущено до іспиту.";

            Listen();
            admission.Handle(petro);
            bool petroOk = Answer(petro) == "Не допущено: навчання не оплачено.";

            Listen();
            admission.Handle(marko);
            bool markoOk = Answer(marko) == "Не допущено: здано не всі лабораторні.";

            Listen();
            admission.Handle(ivan);
            bool ivanOk = Answer(ivan) == "Не допущено: відвідування менше 60%.";

            Listen();
            admission.Handle(sofia);
            bool sofiaOk = Answer(sofia) == "Допущено: є довідка, пропуски не враховуються.";

            Listen();
            admission.Handle(denys);
            bool denysOk = Answer(denys) == "Не допущено: здано не всі лабораторні.";

            Console.WriteLine();
            Check("Олю (усе здано й оплачено) допущено до іспиту", olyaOk);
            Check("Петра (не оплатив) не допущено через оплату", petroOk);
            Check("Марка (3 лабораторні з 5) не допущено через лабораторні", markoOk);
            Check("Івана (відвідування 40%) не допущено через відвідування", ivanOk);
            Check("Софію (відвідування 30%, є довідка) допущено за довідкою", sofiaOk);
            Check("Дениса (є довідка, але 2 лабораторні) не допущено через лабораторні", denysOk);
        }

        /// <summary>
        /// Починає перехоплювати те, що деканат виводить на екран.
        /// </summary>
        private static void Listen()
        {
            heard = new StringWriter();
            Console.SetOut(heard);
        }

        /// <summary>
        /// Повертає вивід на екран, показує рішення деканату про студента й повертає це рішення.
        /// </summary>
        /// <param name="student">Студент, якого щойно перевірили.</param>
        /// <returns>Усе, що деканат вивів під час перевірки.</returns>
        private static string Answer(Student student)
        {
            Console.SetOut(screen);
            string answer = heard.ToString().Trim();
            Console.WriteLine($"{student.Name}: {answer}");
            return answer;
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
