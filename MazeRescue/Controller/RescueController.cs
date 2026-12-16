public class RescueController
{
    private CityMap cityMap;
    
    IPathFinder pathFinder;
    public RescueController(CityMap cityMap,IPathFinder pathFinder)
    {
        this.cityMap = cityMap;
        this.pathFinder = pathFinder;
    }

    public void Run()
    {
       var paramedics =  cityMap.FindParamedics();
       foreach(var paramedic in paramedics)
        {
            pathFinder.FindPath(paramedic);
        }

        
    }
}