namespace BakeryAutomation
{
    
    public abstract class Device
    {
        public string Name { get; }
        public bool IsOn { get; private set; }

        protected Device(string name)
        {
            Name = name;
        }

        public virtual void TurnOn()
        {
            IsOn = true;
        }

        public virtual void TurnOff()
        {
            IsOn = false;
        }

        
        public abstract void Control();

       
        public abstract void Simulate();

        public abstract string GetStatus();
    }
}
