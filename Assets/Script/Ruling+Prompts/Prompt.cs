using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Prompt
{
    
    public string name;
    public string desc;
    public PromptOptions[] options;

    //How long the player has to make a decision on an issue after being alerted
    public float decisionTimer = 20f;
    private bool timerStart = false, timerFinished = true;

    //Save for the scriptable Object
    [SerializeField]
    private ActivePrompt active;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(timerStart&&timerFinished)
        {
            //tick down the timer
            decisionTimer -= Time.deltaTime;
            if(decisionTimer <= 0f)
            {
                timerFinished = true;
                //Doll out out the negative consequences
            }
        }
    }

    public void TransferPromptToSO()
    {
        active.promptName = name;
        active.promptDescription = desc;
        active.optionsList = options;
        active.decisionTimer = decisionTimer;
    }

    public void startDecisionTimer()
    {
        timerStart = true;
    }

    public void SetActivePromptVariable(ActivePrompt scripObject)
    {

    }
}
