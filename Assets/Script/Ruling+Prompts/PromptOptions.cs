using UnityEngine;

[System.Serializable]
public class PromptOptions
{
    public string optionDesc;
    public (string resource, int value)[] cost;
    public (string resource, int value)[] gains;
    public (string resource, int value)[] losses;
}
