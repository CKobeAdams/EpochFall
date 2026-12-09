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
        //grab all of the prompts from the json file
        Debug.Log("Starting the things");
    }

    // Update is called once per frame
    void Update()
    {
        //Do prompt and Ruling scene things
        if (promptOnCooldown)
        {
            Debug.Log("PromptOnCooldown");
            //when the prompts are on cooldown, get the timer to subtract\
            //flip the variable and reset the countDown when the timer is up
            promptCooldownCountdown -= Time.deltaTime;
            if(promptCooldownCountdown <= 0)
            {
                Debug.Log("Prompt is Off Cooldown");
                promptOnCooldown = false;
                promptCooldownCountdown = cooldownForNewPromp;
            }
        }
        else
        {
            //Subtract the count down for the check until it pops
            //when the timer pops the to a randomized check for prompts
            //if there isn't a new prompt, reset the timer to timeBetweenChecks and try again
            //if there is a new prompt 

            if(promptCheckCountdown<=0)
            {
                //roll for a chance at the new prompt
                //if yes pick it and hand it over to the ruling scene
                if(Random.value<=chanceForNewPrompt)
                {
                    //make the new prompt
                    //put the prompt on cooldown

                    RulingManager.instance.CreateNewPrompt();
                    Debug.Log("Making a new Prompt");
                    promptOnCooldown = true;
                    
                }
                else
                {
                    Debug.Log("failed prompt");
                }
                    promptCheckCountdown = timeBetweenChecks;
            }
            else
            {
                //tick down the timer to check for a new prompt
                promptCheckCountdown -= Time.deltaTime;
            }
        }
    }


}
