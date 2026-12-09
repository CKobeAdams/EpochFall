using UnityEngine;

public class RulingManager : MonoBehaviour
{
    public static RulingManager instance;

    public Prompts prompts;
    private string promptsJSON = "prompts.cs";

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        prompts = JsonUtility.FromJson<Prompts>(promptsJSON);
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


