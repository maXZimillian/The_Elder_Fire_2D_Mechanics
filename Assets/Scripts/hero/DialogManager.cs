using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VIDE_Data;

public class DialogManager : MonoBehaviour
{
    public GameObject dialogueContainer;
    public GameObject container_NPC;
    public GameObject container_PLAYER;


    public GameObject playerChoicePrefab;

    public Image picture;
    public Text Name;

    public Text text_NPC;
    public List<Text> text_Choices = new List<Text>();

    // public HeroStats stats;


    bool dialoguePaused = false; //Custom variable to prevent the manager from calling VD.Next
    bool animatingText = false; //Will help us know when text is currently being animated



    IEnumerator NPC_TextAnimator;
    private void Awake()
    {
        //      VD.LoadState(stats.SceneName, true);
    }
    // Start is called before the first frame update
    void Start()
    {
        container_NPC.SetActive(false);
        container_PLAYER.SetActive(false);

    }

    // Update is called once per frame
    public void Interact(VIDE_Assign dialogue)
    {
        if (!VD.isActive)
        {
            Begin(dialogue);
        }
        else
        {
            CallNext();
        }
    }

    void Begin(VIDE_Assign dialogue)
    {
        dialogueContainer.SetActive(true);

        VD.OnNodeChange += UpdateUI;
        VD.OnEnd += End;
        VD.BeginDialogue(dialogue);


    }


    void Update()
    {
        //Lets just store the Node Data variable for the sake of fewer words
        var data = VD.nodeData;

        if (VD.isActive) //If there is a dialogue active
        {
            //Scroll through Player dialogue options if dialogue is not paused and we are on a player node
            //For player nodes, NodeData.commentIndex is the index of the picked choice
            if (!data.pausedAction && data.isPlayer)
            {
                if (Input.GetKeyDown(KeyCode.S))
                {
                    if (data.commentIndex < text_Choices.Count - 1)
                        data.commentIndex++;
                }
                if (Input.GetKeyDown(KeyCode.W))
                {
                    if (data.commentIndex > 0)
                        data.commentIndex--;
                }

                //Color the Player options. Blue for the selected one
                for (int i = 0; i < text_Choices.Count; i++)
                {
                    text_Choices[i].color = Color.white;
                    if (i == data.commentIndex) text_Choices[i].color = Color.yellow;
                }
            }
        }

        //Note you could also use Unity's Navi system
    }



    void UpdateUI(VD.NodeData data)
    {
        foreach (Text op in text_Choices)
            Destroy(op.gameObject);
        text_Choices = new List<UnityEngine.UI.Text>();
        text_NPC.text = "";
        picture.sprite = null;
        Name.text = null;
        container_NPC.SetActive(false);
        container_PLAYER.SetActive(false);



        if (data.isPlayer)
        {
            container_PLAYER.SetActive(true);
            if (data.sprite != null)
                picture.sprite = data.sprite;
            else if (VD.assigned.defaultPlayerSprite != null)
                picture.sprite = VD.assigned.defaultPlayerSprite;

            SetOptions(data.comments);
            if (data.tag.Length > 0)
                Name.text = data.tag;
            //else 
            //    Name.text = stats.Name;

        }
        else
        {
            container_NPC.SetActive(true);
            if (data.sprite != null)
            {
                //For NPC sprite, we'll first check if there's any "sprite" key
                //Such key is being used to apply the sprite only when at a certain comment index
                //Check CrazyCap dialogue for reference
                if (data.extraVars.ContainsKey("sprite"))
                {
                    if (data.commentIndex == (int)data.extraVars["sprite"])
                        picture.sprite = data.sprite;
                    else
                        picture.sprite = VD.assigned.defaultNPCSprite; //If not there yet, set default dialogue sprite
                }
                else //Otherwise use the node sprites
                {
                    picture.sprite = data.sprite;
                }

                text_NPC.text = data.comments[data.commentIndex];
            }

            else if (VD.assigned.defaultNPCSprite != null)
                picture.sprite = VD.assigned.defaultNPCSprite;

            NPC_TextAnimator = DrawText(data.comments[data.commentIndex], 0.02f);
            StartCoroutine(NPC_TextAnimator);

            if (data.tag.Length > 0)
                Name.text = data.tag;
            else
                Name.text = VD.assigned.alias;

        }
    }
    public void SetOptions(string[] choices)
    {
        //Create the choices. The prefab comes from a dummy gameobject in the scene
        //This is a generic way of doing it. You could instead have a fixed number of choices referenced.
        for (int i = 0; i < choices.Length; i++)
        {
            GameObject newOp = Instantiate(playerChoicePrefab.gameObject, playerChoicePrefab.transform.position, Quaternion.identity) as GameObject;
            newOp.transform.SetParent(playerChoicePrefab.transform.parent, true);
            newOp.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 35 - (35 * i));
            newOp.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
            newOp.GetComponent<Text>().text = choices[i];
            newOp.SetActive(true);

            text_Choices.Add(newOp.GetComponent<UnityEngine.UI.Text>());
        }
    }
    void End(VD.NodeData data)
    {
        container_NPC.SetActive(false);
        container_PLAYER.SetActive(false);
        dialogueContainer.SetActive(false);
        VD.OnNodeChange -= UpdateUI;
        VD.OnEnd -= End;
        VD.EndDialogue();
    }
    private void OnDisable()
    {
        if (container_NPC != null)
            End(null);
        //If the script gets destroyed, let's make sure we force-end the dialogue to prevent errors
        //We do not save changes

        // VD.OnActionNode -= ActionHandler;
        VD.OnNodeChange -= UpdateUI;
        VD.OnEnd -= End;
        if (dialogueContainer != null)
            dialogueContainer.SetActive(false);
        VD.EndDialogue();
    }
    public void SetPlayerChoice(int choice)
    {
        VD.nodeData.commentIndex = choice;
        if (Input.GetMouseButtonDown(0))
        {
            VD.Next();
        }
    }
    public void CallNext()
    {
        //Let's not go forward if text is currently being animated, but let's speed it up.
        if (animatingText) { CutTextAnim(); return; }

        if (!dialoguePaused) //Only if
        {
            VD.Next(); //We call the next node and populate nodeData with new data. Will fire OnNodeChange.
        }
    }

    IEnumerator DrawText(string text, float time)
    {
        animatingText = true;

        string[] words = text.Split(' ');

        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i];
            if (i != words.Length - 1) word += " ";

            string previousText = text_NPC.text;

            float lastHeight = text_NPC.preferredHeight;
            text_NPC.text += word;
            if (text_NPC.preferredHeight > lastHeight)
            {
                previousText += System.Environment.NewLine;
            }

            for (int j = 0; j < word.Length; j++)
            {
                text_NPC.text = previousText + word.Substring(0, j + 1);
                yield return new WaitForSeconds(time);
            }
        }
        text_NPC.text = text;
        animatingText = false;
    }
    void CutTextAnim()
    {
        StopCoroutine(NPC_TextAnimator);
        text_NPC.text = VD.nodeData.comments[VD.nodeData.commentIndex]; //Now just copy full text       
        animatingText = false;
    }
}
