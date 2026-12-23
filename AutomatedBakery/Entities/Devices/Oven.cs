namespace BakeryAutomation
{
    
    public class Oven : HeatedChamber
    {
        public DoorSensor Door { get; } = new DoorSensor("Дверцята печі");

        public Oven()
            : base("Електрична піч", new TemperatureSensor("Температура печі", 300), 220, 8.0) { }

        protected override bool HeatingAllowed()
        {
            return IsOn && !Door.IsOpen;     
        }

        public override string GetStatus()
        {
            return base.GetStatus() + $", дверцята {(Door.IsOpen ? "ВІДКРИТО" : "закрито")}";
        }
    }
}
