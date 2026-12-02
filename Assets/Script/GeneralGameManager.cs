using UnityEngine;

public class GeneralGameManager : MonoBehaviour
{
    //These are for the prompting and ruling scene
    [Header("Prompting/Ruling Variables")]
    [SerializeField]//makes it show up in the inspector
    private float promptCheckCountdown;
    [SerializeField]//makes it show up in the inspector
    private float timeBetweenChecks, chanceForNewPrompt, cooldownForNewPromp, promptCooldownCountdown;
    private bool promptOnCooldown = false;
    [Space(20)]
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static GeneralGameManager instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
        //Do prompt and Ruling scene things
    {
        if(promptOnCooldown)
        {
            //when the prompts are on cooldown, get the timer to subtract\
            //flip the variable and reset the countDown when the timer is up
        }
        else
        {
            //Subtract the count down for the check until it pops
            //when the timer pops the to a randomized check for prompts
            //if there isn't a new prompt, reset the timer to timeBetweenChecks and try again
            //if there is a new prompt 
        }
    }
}
