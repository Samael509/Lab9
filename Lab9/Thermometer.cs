public class Thermometer
{
    public event Action TemperatureTooHigh;

    public void Meas(int value)
    {
        if (value > 100)
        {
            TemperatureTooHigh?.Invoke();
        }
    }
}