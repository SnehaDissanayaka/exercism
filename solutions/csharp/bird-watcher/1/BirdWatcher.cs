class BirdCount
{
    private int[] birdsPerDay = {2, 5, 0, 7, 4, 1};
	
    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
    {
        return new int[] {0, 2, 5, 3, 7, 8, 4};
    }

    public int Today()
    {
        return birdsPerDay[birdsPerDay.Length-1];
    }

    public void IncrementTodaysCount()
    {
        birdsPerDay[birdsPerDay.Length-1] = Today() + 1;
    }

    public bool HasDayWithoutBirds()
    {
        foreach (int birds in birdsPerDay)
		{
			if(birds == 0)
				return true;
		}
		return false;
    }

    public int CountForFirstDays(int numberOfDays)
    {
		int sum = 0;
        for(int i = 0; i < numberOfDays; i++)
		{
			sum += birdsPerDay[i];
		}
		return sum;
    }

    public int BusyDays()
    {
		int busyCount = 0;
		
        foreach (int birds in birdsPerDay)
		{
			if(birds >= 5)
				busyCount++;
		}
		
		return busyCount;
    }
}
