using Unity.VisualScripting;
using UnityEngine;

public class MouseFollow : MonoBehaviour
{
    private Vector2 _mP;

    private Camera _cam;
    private GameObject _player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _cam = Camera.main;
        _mP = (Vector2)GetComponent<Transform>().position;
        _player = GameObject.FindWithTag("Player");
    }

    void Update()
    {
        Vector3 mouseWorldPos = _cam.ScreenToWorldPoint(Input.mousePosition);

        _mP = (Vector2)mouseWorldPos;

        mouseWorldPos.z = 0f; // ensure no depth offset in 2D


        this.gameObject.transform.position = Vector2.Lerp((Vector2)_player.transform.position, _mP, 0.25f);
    }
}