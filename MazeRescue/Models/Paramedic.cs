public class Paramedic
{
    public string Name { get; set; }

    public (int row,int col) StartPosition { get; set; }

    public List<(int row,int col)> Path { get; set; }

    public int PathLength { get; set; }

    public bool HasPath => Path != null && Path.Count > 0;

        public Paramedic(string name, (int row,int col) startPosition)
    {
        Name = name;
        StartPosition = startPosition;
        Path = new List<(int row, int col)>();
    }
}