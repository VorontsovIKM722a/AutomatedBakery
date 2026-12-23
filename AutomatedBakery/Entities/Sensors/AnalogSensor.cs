namespace BakeryAutomation
{
    
    public class AnalogSensor
    {
        public string Name { get; }
        public string Unit { get; }
        public double Min { get; }
        public double Max { get; }
        public double Value { get; private set; }

        public AnalogSensor(string name, string unit, double min, double max)
        {
            Name = name;
            Unit = unit;
            Min = min;
            Max = max;
        }

        /// <summary>Записати нове показання (обмежується шкалою датчика).</summary>
        public void Update(double value)
        {
            Value = Math.Clamp(value, Min, Max);
        }

        public override string ToString()
        {
            return $"{Name}: {Value:F1} {Unit}";
        }
    }
}
