
public class BfsPathFinder : IPathFinder
{
private CityMap city { get; set; }
public BfsPathFinder(CityMap map)
{
    city = map;
}

    public void FindPath(Paramedic paramedic)
    {
        var queue = new Queue<(int row,int col)>();
        var seen = new HashSet<(int row,int col)>();
        var parent = new Dictionary<(int row,int col), (int row,int col)>();

        queue.Enqueue(paramedic.StartPosition);
        seen.Add(paramedic.StartPosition);
        var H = (-1,-1);

        while(queue.Count > 0)
        {
            var current = queue.Dequeue();

            if(city.Map[current.row,current.col] == "H")
            {
                H = (current.row,current.col);
                break;
            }

            var neighbours = city.GetNeighbours(current);
            foreach (var neighbour in neighbours)
            {
                if(city.Map[neighbour.row,neighbour.col] != "B" && !seen.Contains(neighbour))
                {
                    seen.Add(neighbour);
                    parent[neighbour] = current;
                    queue.Enqueue(neighbour);
                }
            }
        }
        if(H == (-1,-1))
{
    paramedic.PathLength = 0;
    return;
}
        var path = ReconstructPath(parent, H,paramedic.StartPosition);
        paramedic.Path = path;
        paramedic.PathLength = path.Count;
    }

    private List<(int row,int col)> ReconstructPath(Dictionary<(int row, int col), (int row, int col)> parent, (int, int) h, (int row, int col) startPosition)
    {
        var list = new List<(int row,int col)>();
        var current = h;
        while(current != startPosition)
        {
            list.Add(current);
            current = parent[current];
        }

        list.Reverse();
        return list;
    }
}