class RemoteControlCar
{
    private int speed;
    private int batteryDrain;
    private int drives = 0;

    public RemoteControlCar(int speed, int batteryDrain)
    {
        this.speed = speed;
        this.batteryDrain = batteryDrain;
    }

    public bool BatteryDrained()
    {
        int batteryLeft = 100 - (this.batteryDrain * this.drives);
        return batteryLeft < this.batteryDrain;
    }

    public int DistanceDriven() => this.speed * this.drives;

    public void Drive()
    {
        if (BatteryDrained())
        {
            return;
        }
        this.drives++;
    }

    public static RemoteControlCar Nitro() => new RemoteControlCar(50, 4);

}

class RaceTrack
{
    private int distance;

    public RaceTrack(int distance)
    {
        this.distance = distance;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
        while (car.DistanceDriven() < this.distance && !car.BatteryDrained())
        {
            car.Drive();
        }
        return car.DistanceDriven() >= this.distance;
    }
}