using UnityEngine;

public class VisibilityTrigger : MonoBehaviour
{

    [SerializeField] public GameObject[] targetObjects;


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
    }
}
