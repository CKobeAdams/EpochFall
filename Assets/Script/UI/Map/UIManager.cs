using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField]
    private Button rulingButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rulingButton.gameObject.SetActive(false);

        RulingManager.instance.EmptyPromptQueue.AddListener(TurnOffRulingButton);
        RulingManager.instance.PopulatedPromptQueue.AddListener(TurnOnRulingButton);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnOffRulingButton()
    {
        //double check to make sure that the queue is empty and turn the queue off
        //rulingButton.GameObject.SetActive(false);
        rulingButton.gameObject.SetActive(false);
    }

    public void TurnOnRulingButton()
    {
        //turn the button on and start the decision timer
        //rulingButton.GameObject.SetActive(true);
        rulingButton.gameObject.SetActive(true);
    }
}
