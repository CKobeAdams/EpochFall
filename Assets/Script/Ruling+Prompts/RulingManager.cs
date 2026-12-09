using UnityEngine;

public class RulingManager : MonoBehaviour
{
    public static RulingManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void CreateNewPrompt()
    {
        //this will make a new prompt and add it to the queue of prompts
        
    }
}
