    namespace BakeryAutomation
{
    public class ProofingChamber : HeatedChamber
    {
        public HumiditySensor Humidity { get; } = new HumiditySensor("Вологість вистоювання");
        public double TargetHumidity { get; set; } = 80;   
        public bool HumidifierOn { get; private set; }

        public ProofingChamber()
            : base("Камера вистоювання", new TemperatureSensor("Температура вистоювання", 60), 38, 1.0)
        {
            Humidity.Update(40);
        }

        public override void Control()
        {
            base.Control();   

            if (!IsOn) HumidifierOn = false;
            else if (Humidity.Value < TargetHumidity - 5) HumidifierOn = true;
            else if (Humidity.Value > TargetHumidity + 5) HumidifierOn = false;
        }

        public override void Simulate()
        {
            base.Simulate();
            double h = Humidity.Value;
            h += HumidifierOn ? 10 : -3;
            Humidity.Update(Math.Max(h, 40));      
        }

        public override string GetStatus()
        {
            return base.GetStatus() + $", {Humidity}, зволожувач {(HumidifierOn ? "ON" : "OFF")}";
        }
    }
}
