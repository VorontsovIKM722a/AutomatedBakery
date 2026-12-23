namespace BakeryAutomation
{
    
    public abstract class HeatedChamber : Device
    {
        public TemperatureSensor Temperature { get; }
        public double TargetTemp { get; set; }
        public bool HeaterOn { get; protected set; }

        private const double Hysteresis = 1.0;  
        private readonly double _heatRate;       

        protected HeatedChamber(string name, TemperatureSensor sensor, double targetTemp, double heatRate)
            : base(name)
        {
            Temperature = sensor;
            TargetTemp = targetTemp;
            _heatRate = heatRate;
            Temperature.Update(20);            
        }

        
        protected virtual bool HeatingAllowed()
        {
            return IsOn;
        }

        public override void Control()
        {
            if (!HeatingAllowed()) HeaterOn = false;
            else if (Temperature.Value < TargetTemp - Hysteresis) HeaterOn = true;
            else if (Temperature.Value > TargetTemp + Hysteresis) HeaterOn = false;
        }

        public override void Simulate()
        {
            
            double t = Temperature.Value;
            if (HeaterOn) t += _heatRate;
            else if (t > 20) t -= 1;
            Temperature.Update(t);
        }

        public override string GetStatus()
        {
            return $"{Name}: {(IsOn ? "увімк" : "вимк")}, {Temperature} (уставка {TargetTemp} °C), нагрівач {(HeaterOn ? "ON" : "OFF")}";
        }
    }
}
