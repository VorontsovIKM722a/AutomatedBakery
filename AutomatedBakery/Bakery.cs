namespace BakeryAutomation
{
    
    public class Bakery
    {
        public DoughMixer Mixer { get; } = new DoughMixer();
        public FermentationTank Fermenter { get; } = new FermentationTank();
        public ProofingChamber Proofer { get; } = new ProofingChamber();
        public Oven Oven { get; } = new Oven();
        public Conveyor Conveyor { get; } = new Conveyor();
        public FormingMachine Former { get; }
        public PackingMachine Packer { get; }

        public List<Device> Devices { get; }

        public Bakery()
        {
            
            Former = new FormingMachine(Conveyor);
            Packer = new PackingMachine(Former);

            Devices = new List<Device> { Mixer, Fermenter, Proofer, Oven, Conveyor, Former, Packer };
        }

        public void Start()
        {
            foreach (Device d in Devices) d.TurnOn();
        }

        public void Stop()
        {
            foreach (Device d in Devices) d.TurnOff();
        }

       
        public void Update()
        {
            foreach (Device d in Devices) d.Control();
            foreach (Device d in Devices) d.Simulate();
        }

        public void PrintStatus()
        {
            foreach (Device d in Devices) Console.WriteLine("  " + d.GetStatus());
        }
    }
}
