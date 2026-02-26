using UnityEngine;
using UnityEngine.InputSystem;

public class Shoot : MonoBehaviour
{
    private GameObject _bullet;
    [SerializeField] private float _bulletSpeed;
    [SerializeField] public float _damage;
    public Rigidbody2D rb2D;

    void Start()
    {
        _bullet = Resources.Load<GameObject>("Prefabs/Bullet");
    }

    void Update()
    {
        if (true == true)
        {

        }
    }

    public void pewPew(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            //Instantiate(_bullet, transform.position, transform.rotation);
            
        }
    }
}
