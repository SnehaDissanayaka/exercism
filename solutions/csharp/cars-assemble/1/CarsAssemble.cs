static class AssemblyLine
{
	private const int carsProducedInHour = 221;
	
    public static double SuccessRate(int speed)
    {
        if(speed == 0)
			return 0.0;
		else if(0 < speed && speed <= 4)
			return 1.0;
		else if(4 < speed && speed <= 8)
			return 0.9;
		else if( speed == 9)
			return 0.8;
		else if(speed == 10)
			return 0.77;
		else 
			return 0.0;
    }
    
    public static double ProductionRatePerHour(int speed)
    {
		var successRate = SuccessRate(speed);
        return speed * carsProducedInHour * successRate;
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        var prodRatePerHour = ProductionRatePerHour(speed);
		return (int)(prodRatePerHour/60);
    }
}
