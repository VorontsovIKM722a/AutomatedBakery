namespace BakeryAutomation
{
   
    public class DoughMixer : Device
    {
        public SpeedSensor Speed { get; } = new SpeedSensor("Швидкість тістоміса");
        public double TargetSpeed { get; set; } = 120;   // об/хв

        private double _command;  

        public DoughMixer() : base("Тістомісильна машина") { }

        public override void Control()
        {
            _command = IsOn ? TargetSpeed : 0;
        }

        public override void Simulate()
        {
           
            double step = 40;
            double v = Speed.Value;
            if (v < _command) v = Math.Min(v + step, _command);
            else if (v > _command) v = Math.Max(v - step, _command);
            Speed.Update(v);
        }

        public override string GetStatus()
        {
            return $"{Name}: {(IsOn ? "увімк" : "вимк")}, {Speed}";
        }
    }
}
