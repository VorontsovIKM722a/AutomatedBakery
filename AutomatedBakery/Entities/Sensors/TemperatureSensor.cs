namespace BakeryAutomation
{
    
    public class TemperatureSensor : AnalogSensor
    {
        public TemperatureSensor(string name, double max)
            : base(name, "°C", 0, max) { }
    }
}
