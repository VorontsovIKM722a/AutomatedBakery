namespace BakeryAutomation
{
    
    public class DiscreteSensor
    {
        public string Name { get; }
        public bool State { get; private set; }

        public DiscreteSensor(string name)
        {
            Name = name;
        }

        public void Update(bool state)
        {
            State = state;
        }

        public override string ToString()
        {
            return $"{Name}: {(State ? "так" : "ні")}";
        }
    }
}
