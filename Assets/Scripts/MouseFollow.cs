using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseFollow : MonoBehaviour
{
    private Vector2 _mSP;
    private Vector2 _mP;
    private Vector2 _difference;


    private Camera _cam;
    private GameObject _player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _cam = gameObject.GetComponentInSibling<Camera>();
        _mP = (Vector2)GetComponent<Transform>().position;
        _player = transform.parent.gameObject;

        gameObject.GetComponentInSibling<CinemachineBrain>().ChannelMask = (OutputChannels)(1<< gameObject.GetComponentInSibling<PlayerInput>().playerIndex + 1);
        gameObject.GetComponentInSibling<CinemachineCamera>().OutputChannel = (OutputChannels)(1 << gameObject.GetComponentInSibling<PlayerInput>().playerIndex + 1);
    }

    void Update()
    {
        if (_mSP != Vector2.zero)
        {
            _mP = _cam.ScreenToWorldPoint(_mSP);
            _difference = _mP - (Vector2)_player.transform.position;
            _mP = (Vector2)_player.transform.position + _difference /* Mathf.Min(_difference.magnitude, 3.5f)*/;
        }

        this.gameObject.transform.position = Vector2.Lerp((Vector2)_player.transform.position, _mP, 0.20f);

        /*   
            Vector3 mouseWorldPos = _cam.ScreenToWorldPoint(Input.mousePosition);

            _mP = (Vector2)mouseWorldPos;

            mouseWorldPos.z = 0f; // ensure no depth offset in 2D

            this.gameObject.transform.position = Vector2.Lerp((Vector2)_player.transform.position, _mP, 0.25f);
        */
    }

    public void Controller_Aim(InputAction.CallbackContext ctx)
    {
        _mSP = Vector2.zero;
        _mP = (Vector2)_player.transform.position + ctx.ReadValue<Vector2>();
    }

    public void Mouse_Aim(InputAction.CallbackContext ctx)
    {
        _mSP = ctx.ReadValue<Vector2>();
    }
}