using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerEndingSlab : MonoBehaviour
{
    //this script is within player
   [SerializeField] private GameObject EndingSlab;
   //list of actions VVV
   public enum PromptTypes
    {
        Keyboard,
        Controller,
        Hands
    };

   [SerializeField] private TMP_Text nextLevelPrompt;
   private bool inAlready;

   void Start()
    {
        inAlready = false;
        nextLevelPrompt.enabled = false;
    }

   
   void Update()
    {
      //when player goes into the boxcollider of EndingSlab, within its confines, prompt to go to next level
      //depending on level number, either initate next level or end the game
      if (transform.position.x < EndingSlab.transform.position.x - 2f ||
      transform.position.x > EndingSlab.transform.position.x + 2f ||
      transform.position.z < EndingSlab.transform.position.z - 2f || 
      transform.position.z > EndingSlab.transform.position.z + 2f)
        {
            inAlready = false;
            nextLevelPrompt.enabled = false;
        }
    
      if (transform.position.x > EndingSlab.transform.position.x - 2f &&
      transform.position.x < EndingSlab.transform.position.x + 2f &&
      transform.position.z > EndingSlab.transform.position.z - 2f && 
      transform.position.z < EndingSlab.transform.position.z + 2f)
      {
        if (inAlready == true)
        {
            return;  
        }

        //prompt once, if player goes out, prompt fades
        if (inAlready == false)
        {
        Debug.Log("Reached.");
        if (PromptTypes.Keyboard == PromptTypes.Keyboard)
        {nextLevelPrompt.text = $"Hold space on the {PromptTypes.Keyboard} to continue";}
        // if controller, hands, etc.
        // note that space must be changed into a var or something else
        // for when the player changes a keybind
        nextLevelPrompt.enabled = true;
        inAlready = true;

        }
      }

      
    }
}

    
