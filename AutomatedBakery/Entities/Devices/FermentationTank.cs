namespace BakeryAutomation
{
   
    public class FermentationTank : HeatedChamber
    {
        public FermentationTank()
            : base("Ємності бродіння", new TemperatureSensor("Температура бродіння", 50), 30, 0.5) { }
    }
}
