namespace Lab41_44_Task4
{
    /// <summary>
    /// Ящірка з крилами, як у птаха. Літає, поки їй менше 10 років.
    /// </summary>
    public class WingedLizard : BaseDecorator
    {
        public WingedLizard(Lizard lizard) 
            : base(lizard)
        {
        }

        /// <summary>
        /// Повертає перелік того, що істота вміє робити у своєму віці.
        /// </summary>
        /// <returns>Здібності через кому.</returns>
        public override string Act()
        {
            return base.Act() + ", " + (Age < 10 ? "flying" : "too old to fly");
        }
    }
}