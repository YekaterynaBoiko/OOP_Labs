namespace Lab41_44_Task4
{
    /// <summary>
    /// Ящірка, що дихає вогнем.
    /// </summary>
    public class FireLizard : BaseDecorator
    {
        public FireLizard(Lizard lizard)
            : base(lizard)
        {
        }

        /// <summary>
        /// Повертає перелік того, що істота вміє робити у своєму віці.
        /// </summary>
        /// <returns>Здібності через кому.</returns>
        public override string Act()
        {
            return base.Act() + ", breathing fire";
        }
    }
}
