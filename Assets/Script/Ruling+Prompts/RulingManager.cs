using UnityEngine;
using System.IO;

public class RulingManager : MonoBehaviour
{
    public static RulingManager instance;

    public Prompts prompts;
    private string promptsJSON = "./Assets/Script/Ruling+Prompts/prompts.json";
    private string promptsJSONtext;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        promptsJSONtext = System.IO.File.ReadAllText(promptsJSON);
        prompts = JsonUtility.FromJson<Prompts>("{\"prompts\":"+promptsJSONtext+"}");
        Debug.Log(prompts.promptsList.Length);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void CreateNewPrompt()
    {
        //this will make a new prompt and add it to the queue of prompts
        
    }

    private void LoadPromptsFromJson()
    {

    }
}


