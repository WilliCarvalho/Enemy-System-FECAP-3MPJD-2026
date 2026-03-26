using UnityEngine;

public class PlayerBehaviour : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    
    private InputManager inputManager;

    private Rigidbody rigidbody;

    private void Awake()
    {
        inputManager = new InputManager();
        rigidbody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float moveX = inputManager.GetInputDirection().x * moveSpeed * Time.deltaTime;
        float moveZ = inputManager.GetInputDirection().y * moveSpeed * Time.deltaTime;
        rigidbody.linearVelocity = new Vector3(moveX, rigidbody.linearVelocity.y, moveZ);
    }

}
