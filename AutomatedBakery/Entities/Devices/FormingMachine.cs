namespace BakeryAutomation
{
    
    public class FormingMachine : Device
    {
        private readonly Conveyor _conveyor;      
        private bool _prevPresence;               
        private bool _startForming;              

        public int FormedCount { get; private set; }
        public bool Busy { get; private set; }

        public FormingMachine(Conveyor conveyor) : base("Формувальна машина")
        {
            _conveyor = conveyor;
        }

        public override void Control()
        {
            bool present = _conveyor.Presence.State;

           
            _startForming = IsOn && present && !_prevPresence;
            _prevPresence = present;

            Busy = IsOn && present;
        }

        public override void Simulate()
        {
            if (_startForming) FormedCount++;
        }

        public override string GetStatus()
        {
            return $"{Name}: {(IsOn ? "увімк" : "вимк")}, {(Busy ? "формує" : "очікує")}, сформовано: {FormedCount}";
        }
    }
}
