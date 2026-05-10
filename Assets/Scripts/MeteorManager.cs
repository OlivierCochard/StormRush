using UnityEngine;

public class MeteorManager : MonoBehaviour
{
    public GameObject lavaPrefab;

    void Start(){
        Invoke("SpawnLava", 1);
        Destroy(gameObject, 1f + 1f/12f);
    }

    void SpawnLava(){
        GameObject obj = Instantiate(lavaPrefab);
        obj.transform.position = transform.position;
    }
}
