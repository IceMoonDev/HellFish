using UnityEngine;
using UnityEngine.Events;

public class SpaceButton : MonoBehaviour
{
    public UnityEvent actionEspace;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ActiverAction();
        }
    }

    public void ActiverAction()
    {
        actionEspace.Invoke();
    }
}