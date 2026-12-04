using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    [SerializeField] private GameObject BeginningSlab;
    [SerializeField] private Vector3 spawnPos = new Vector3(-1f, 1f, -1f);
    void Start()
    {
        //when spawned into a new floor, spawn player on top of the beginning slab
        transform.position = BeginningSlab.transform.position + new Vector3(spawnPos.x, spawnPos.y, spawnPos.z);

    }
}
