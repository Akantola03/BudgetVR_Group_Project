using UnityEngine;

public class OrbitingTrigger : MonoBehaviour
{
    public PlanetOrbit[] planets;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            foreach (PlanetOrbit p in planets)
            {
                if (p != null)
                {
                   p.isOrbiting = true; 
                }
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            foreach (PlanetOrbit p in planets)
            {
                if (p != null)
                {
                   p.isOrbiting = false; 
                }
            }
        }
    }

}