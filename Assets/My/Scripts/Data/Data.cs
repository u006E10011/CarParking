using System.Collections.Generic;

[System.Serializable]
public class Data
{
    public float AllTimeOfPassege = 0;

    public List<float> TimeOfPassege = new()
    {
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0
    };

    public List<bool> PassedLevel = new(20)
    {
        false, false, false, false, false, false, false, false, false, false,
        false, false, false, false, false, false, false, false, false, false,
        false, false, false, false, false
    };
}
