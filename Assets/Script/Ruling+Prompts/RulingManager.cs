using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;
using UnityEngine.Events;

public class RulingManager : MonoBehaviour
{
    public static RulingManager instance;

    public UnityEvent EmptyPromptQueue = new UnityEvent();
    public UnityEvent PopulatedPromptQueue = new UnityEvent();

    private Queue<Prompt> promptQueue;


    [Header("Total Prompts")]
    public Prompts prompts;
    private string promptsJSON = "./Assets/Script/Ruling+Prompts/prompts.json";
    private string promptsJSONtext;
    [Space(20)]

    [Header("Scriptable Objects")]
    [SerializeField]
    private ActivePrompt activePrompt;
    
    



    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       promptQueue = new Queue<Prompt>();

        LoadPromptsFromJson();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void CreateNewPrompt()
    {
        if(promptQueue.Count == 0)
        {
            PopulatedPromptQueue?.Invoke();
        }
        //this will make a new prompt and add it to the queue of prompts
        //Maybe needs to be filtered for the promprs that are actually playable/usable/available
        float totalPromptsLength = prompts.promptsList.Length;
        int promptID = (int)Math.Floor(totalPromptsLength * UnityEngine.Random.value);

        prompts.promptsList[promptID].SetActivePromptVariable(activePrompt);
        promptQueue.Enqueue(prompts.promptsList[promptID]);

        

        
    }

    private void LoadPromptsFromJson()
    {
        promptsJSONtext = System.IO.File.ReadAllText(promptsJSON);
        prompts = JsonUtility.FromJson<Prompts>("{\"promptsList\":" + promptsJSONtext + "}");
        
    }

    public void PopToActivePrompt()
    {

        promptQueue.Dequeue().TransferPromptToSO();
        if(promptQueue.Count == 0)
        {
            EmptyPromptQueue?.Invoke();
        }
    }
}


