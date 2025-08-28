using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class heroUIcontroller : MonoBehaviour
{
    private heroController player;

    void Start()
    {
        // player = FindObjectOfType<heroController>();
        // EventTrigger jumpTrigger =
        //     GameObject.Find("Jump").AddComponent<EventTrigger>();
        // EventTrigger.Entry entryJump = new EventTrigger.Entry();
        // entryJump.eventID = EventTriggerType.PointerDown;
        // entryJump.callback.AddListener((data) => player.Jump());
        // jumpTrigger.triggers.Add (entryJump);

        // EventTrigger rollTrigger =
        //     GameObject.Find("Roll").AddComponent<EventTrigger>();
        // EventTrigger.Entry entryRoll = new EventTrigger.Entry();
        // entryRoll.eventID = EventTriggerType.PointerDown;
        // entryRoll.callback.AddListener((data) => player.Roll());
        // rollTrigger.triggers.Add (entryRoll);
    }
}
