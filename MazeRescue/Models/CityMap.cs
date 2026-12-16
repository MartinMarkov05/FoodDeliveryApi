public class CityMap
{
    public string[,] Map { get; private set; }
     private readonly int M;
    private readonly int N;
    public CityMap(int m,int n)
    {
        M = m;
        N = n;
        Map = new string[M,N];
    }

     public bool ReadMap()
    {
        for (int i = 0; i < M; i++)
        {   
        
            string line =  Console.ReadLine();
            if(line == null)
            {
               System.Console.WriteLine("Invalid input");
               return false; 
            }
            string[] arr = line.Split(" ");
            if(arr.Length != N )
            {
                Console.WriteLine("Invalid Input");
                return false;
            }
            
            for (int j = 0; j < N; j++)
            {
                 if(!Enum.TryParse(arr[j], out CellType symbol))
                {
                    System.Console.WriteLine("Invalid symbol!");
                    return false;
                }
                Map[i,j] = arr[j];
            }
        }
        return true;
    }

     public bool ValidateMap()
    {
        int fCount = 0;
        int astronautCount = 0;

        for (int i = 0; i < Map.GetLength(0); i++)
        {
            for (int j = 0; j < Map.GetLength(1); j++)
            {
                if(Map[i,j] == "F")
                fCount++;

                if(Map[i,j] == "S1" || Map[i,j] == "S2" ||Map[i,j] == "S3") 
                astronautCount++;
            }
        }

        if(fCount > 1)
        {
            System.Console.WriteLine("More than 1 finally detected");
            return false;
        }

        if(!(astronautCount >= 1 && astronautCount <= 3))
        {
            System.Console.WriteLine("More than three or less than 1 astronauts detected");
            return false;
        }

        return true;
    }

    internal List<Paramedic> FindParamedics()
    {
        var list = new List<Paramedic>();
        for (int i = 0; i < Map.GetLength(0); i++)
        {
            for (int j = 0; j < Map.GetLength(1); j++)
            {
                if(Map[i,j] == "P1" || Map[i,j] == "P2")
                {
                    list.Add(new Paramedic(Map[i,j],(i,j)));
                }
            }
        }
        return list;
    }

 public List<(int row,int col)> GetNeighbours((int row,int col) position)
    {   
        var list =  new List<(int row, int col)>();

        (int row,int col) up = (position.row - 1,position.col);
        (int row,int col)  down = (position.row + 1,position.col);
        (int row,int col)  right = (position.row,position.col + 1);
        (int row,int col)  left = (position.row,position.col -1);

        if(up.row >= 0 && up.row < M &&
            up.col >= 0 && up.col < N)
            list.Add(up);
        
            if(down.row >= 0 && down.row < M &&
            down.col >= 0 && down.col < N)
            list.Add(down);
   
           if(right.row >= 0 && right.row < M
            && right.col >= 0 && right.col < N)
            list.Add(right);

            if(left.row >= 0 && left.row < M &&
            left.col >= 0 && left.col < N)
            list.Add(left);

        return list;
    }
}

 public enum CellType
{
    P1, 
    P2, 
    H, 
    R, 
    B, 
    T, 
}