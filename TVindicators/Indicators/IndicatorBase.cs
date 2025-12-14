namespace TVindicators.Indicators
{
    public abstract class IndicatorBase
    {
        protected IndicatorBase(string name)
        {
            Name = name;
        }

        public string Name { get; }
    }
}
