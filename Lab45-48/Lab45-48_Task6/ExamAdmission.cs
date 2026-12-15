using System;

namespace Lab45_48_Task6
{
    /// <summary>
    /// Деканат: вирішує, чи допустити студента до іспиту.
    /// </summary>
    public class ExamAdmission
    {
        private readonly IAdmissionCheck _firstCheck;

        public ExamAdmission()
        {
            PaymentCheck payment = new PaymentCheck();
            LabsCheck labsCheck = new LabsCheck();
            CertificateCheck certificateCheck = new CertificateCheck();
            AttendanceCheck attendanceCheck = new AttendanceCheck();

            payment.SetNext(labsCheck)
                .SetNext(certificateCheck)
                .SetNext(attendanceCheck);

            _firstCheck = payment;
        }
        /// <summary>
        /// Перевіряє студента й виводить рішення деканату.
        /// </summary>
        /// <param name="student">Студент, який хоче складати іспит.</param>
        public void Handle(Student student)
        {
            _firstCheck.Handle(student);
        }
    }
}
