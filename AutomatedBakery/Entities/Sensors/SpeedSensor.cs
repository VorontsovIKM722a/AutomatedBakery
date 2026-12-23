namespace BakeryAutomation
{
    
    public class SpeedSensor : AnalogSensor
    {
        public SpeedSensor(string name)
            : base(name, "об/хв", 0, 300) { }
    }
}
