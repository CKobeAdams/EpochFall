using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ActivePrompt", menuName = "Scriptable Objects/ActivePrompt")]
public class ActivePrompt : ScriptableObject
{
    public string promptName;
    public string promptDescription;
    public PromptOptions[] optionsList;
    public float decisionTimer;
}
