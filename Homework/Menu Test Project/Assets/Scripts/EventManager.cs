using UnityEngine;
using System.Collections;
public class EventManager : MonoBehaviour
{
    public delegate void ClickAction();

    public static event ClickAction OnClicked;
//now we can enable and disable behavior based on the player's state
    bool isDead = false;
    bool isAlive = true;
    void OnGUI()
    {
        if (GUI.Button(new Rect(Screen.width/2-50, 5, 100, 30), "Click"))
        {
            if (OnClicked != null && isAlive)
            {
                OnClicked();
            }
        }
    }
}