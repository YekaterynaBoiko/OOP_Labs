namespace Lab45_48_Task6
{
    /// <summary>
    /// Студент, якого деканат допускає або не допускає до іспиту.
    /// </summary>
    public class Student
    {
        /// <summary>
        /// Ім'я студента.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Чи оплачено навчання.
        /// </summary>
        public bool Paid { get; set; }

        /// <summary>
        /// Скільки лабораторних здано (усього їх 5).
        /// </summary>
        public int LabsDone { get; set; }

        /// <summary>
        /// Відвідування занять у відсотках.
        /// </summary>
        public int Attendance { get; set; }

        /// <summary>
        /// Чи є довідка про хворобу.
        /// </summary>
        public bool HasCertificate { get; set; }
    }
}
