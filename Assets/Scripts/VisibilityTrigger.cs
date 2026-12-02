using UnityEngine;

public class VisibilityTrigger : MonoBehaviour
{

    [SerializeField] public GameObject[] targetObjects;

    private int invisibleLayer;
    private int originalLayer;

    void Start()
    {
        invisibleLayer = LayerMask.NameToLayer("Invisible");
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            SetVisibility(false);
        }
    }


    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            SetVisibility(true);
        }
    }

    private void SetVisibility(bool visible)
    {
        
        foreach (GameObject obj in targetObjects)
        {
            if (obj != null)
            {
                obj.SetActive(visible);
            }
        }
        /*
        foreach (GameObject obj in targetObjects)
        {
            if (visible)
            {
                obj.layer = originalLayer;
            }
            else
            {
                originalLayer = obj.layer;
                obj.layer = invisibleLayer;
            }
        }
        */
    }
}
