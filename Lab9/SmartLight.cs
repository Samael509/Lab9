using Newtonsoft.Json;

public class SmartLight
{
    public bool IsOn { get; set; }
    public int Brightness { get; set; }

    public event Action OnStateC;

    public void Toggle()
    {
        IsOn = !IsOn;
        OnStateC.Invoke();
    }

    public string Serialize()
    {
        return JsonConvert.SerializeObject(this);
    }

    public static SmartLight Deserialize(string json)
    {
        return JsonConvert.DeserializeObject<SmartLight>(json);
    }
}