namespace BakeryAutomation
{
   
    public class PackingMachine : Device
    {
        private readonly FormingMachine _former;  
        private bool _pack;                       

        public int PackedCount { get; private set; }
        public bool Busy { get; private set; }

        public PackingMachine(FormingMachine former) : base("Нарізання та пакування")
        {
            _former = former;
        }

        public override void Control()
        {
            _pack = IsOn && _former.FormedCount > PackedCount;
            Busy = _pack;
        }

        public override void Simulate()
        {
            if (_pack) PackedCount++;     
        }

        public override string GetStatus()
        {
            return $"{Name}: {(IsOn ? "увімк" : "вимк")}, {(Busy ? "пакує" : "очікує")}, запаковано: {PackedCount}";
        }
    }
}
