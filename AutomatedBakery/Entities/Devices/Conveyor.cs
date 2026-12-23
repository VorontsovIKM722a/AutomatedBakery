namespace BakeryAutomation
{
    
    public class Conveyor : Device
    {
        public PresenceSensor Presence { get; } = new PresenceSensor("Заготовка на конвеєрі");

        private int _tick;

        public Conveyor() : base("Конвеєр") { }

        public override void Control()
        {
            
        }

        public override void Simulate()
        {
            if (IsOn) _tick++;
            
            Presence.Update(IsOn && _tick % 4 < 2);
        }

        public override string GetStatus()
        {
            return $"{Name}: {(IsOn ? "увімк" : "вимк")}, {Presence}";
        }
    }
}
