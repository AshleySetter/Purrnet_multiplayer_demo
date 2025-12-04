using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Rigidbody2D rigidBody;

    private float walkSpeed = 3;
    private float jumpImpulse = 10;

    private void Start()
    {
        GameInput.Instance.OnJumpAction += GameInput_OnJumpAction;
    }

    private void GameInput_OnJumpAction(object sender, EventArgs e)
    {
        rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, jumpImpulse);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVectorNormalised();
        rigidBody.linearVelocity = new Vector2(inputVector[0] * walkSpeed, rigidBody.linearVelocity.y);
    }
}
