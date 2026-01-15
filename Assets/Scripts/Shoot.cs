using UnityEngine;

public class Shoot : MonoBehaviour
{
    private GameObject _bullet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _bullet = Resources.Load<GameObject>("Prefabs/Bullet");
    }

    // Update is called once per frame
    void Update()
    {
        if (true == true)
        {

        }
    }
}
