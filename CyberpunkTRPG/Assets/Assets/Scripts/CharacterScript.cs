using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class CharacterScript : MonoBehaviour
{
    private objectScript objectScript;

    public GameObject characterInfo;

    public string characterName;

    public InputAction interactWith;
    private GameObject interactObject;

    // gets characters postion on defines which cell it is on
    void Start()
    {

    }

    void OnEnable()
    {
        interactWith.Enable();
    }

    void OnDisable()
    {
        interactWith.Disable();
    }


    void Update() 
    {
        if(interactWith.triggered) 
        {
            if(interactObject)
            {
                objectScript.objectUI.SetActive(true);
                objectScript.CameraToObject(interactObject.transform.position);
                this.gameObject.GetComponent<MeshRenderer>().enabled = false;
            }
        }
    }

    void OnTriggerEnter(Collider collision) 
    {
        if(collision.gameObject.CompareTag("Interactable")) 
        {
            interactObject = collision.gameObject;
            objectScript = interactObject.GetComponent<objectScript>();
        }
    }

}
