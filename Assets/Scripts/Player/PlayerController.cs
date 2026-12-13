using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private Transform _playerCamera;
    [SerializeField]
    private float _walkSpeed;
    [SerializeField]
    private float _jumpPower;

    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        var r = transform.eulerAngles;
        r.y = _playerCamera.eulerAngles.y;
        transform.eulerAngles = r;
    }

    public void Walk(InputEventContext context)
    {
        var value = context.Vector2Value * _walkSpeed;
        var v = _rb.linearVelocity;
        _rb.linearVelocity = Quaternion.LookRotation(transform.forward, Vector3.up) * new Vector3(value.x, v.y, value.y);
    }

    public void Jump(InputEventContext context)
    {
        var v = _rb.linearVelocity;
        _rb.linearVelocity = new(v.x, _jumpPower, v.y);
    }
}
