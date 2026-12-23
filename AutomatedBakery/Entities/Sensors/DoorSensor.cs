namespace BakeryAutomation
{
    
    public class DoorSensor : DiscreteSensor
    {
        public DoorSensor(string name) : base(name) { }

        public bool IsOpen
        {
            get { return State; }
        }
    }
}
