using UnityEngine;
namespace GoldenLightning
{
    public class GreenMiddleScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float random = Random.Range(-7, -3);
        Vector3 current = transform.position;
        transform.position = new Vector3(random,current.y, current.z);
    }
}
}

