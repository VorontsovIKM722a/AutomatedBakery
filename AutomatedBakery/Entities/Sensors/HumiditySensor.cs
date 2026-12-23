namespace BakeryAutomation
{
    
    public class HumiditySensor : AnalogSensor
    {
        public HumiditySensor(string name)
            : base(name, "%", 0, 100) { }
    }
}
