using UnityEngine;

[CreateAssetMenu(fileName = "ActivePrompt", menuName = "Scriptable Objects/ActivePrompt")]
public class ActivePrompt : ScriptableObject
{
    public string promptName;
    public string promptDescription;
    public (string resource, int value)[] cost;
    public (string resource, int value)[] gains;
    public (string resource, int value)[] losses;
    public float decisionTimer;
}
