using UnityEngine;

namespace GlosColGames
{
    [RequireComponent(typeof(CharacterController))]
    public class NewPlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;

        [Header("Mouse Look")]
        public float mouseSensitivity = 2f;
        public Transform playerCamera;

        [Header("Jumping")]
        [Tooltip("How high the jump goes (in metres) when the jump button is held")]
        public float jumpHeight = 1.5f;

        [Tooltip("Stronger than real-world gravity (-9.81) so jumps feel snappy, not floaty")]
        public float gravity = -25f;

        [Tooltip("Extra gravity while falling, so you come down faster than you go up")]
        public float fallMultiplier = 1.5f;

        [Tooltip("Extra gravity if jump is let go early: tap for a small hop, hold for a full jump")]
        public float lowJumpMultiplier = 2f;

        [Tooltip("Seconds after walking off an edge where you can still jump")]
        public float coyoteTime = 0.15f;

        [Tooltip("Seconds before landing where a jump press is remembered")]
        public float jumpBufferTime = 0.15f;

        private CharacterController controller;
        private Vector3 velocity;
        private float xRotation = 0f;
        private float lastGroundedTime = -1f;
        private float lastJumpPressedTime = -1f;

        void Start()
        {
            controller = GetComponent<CharacterController>();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            Look();

            Vector3 move = GetMoveDirection() * moveSpeed;

            HandleJumpAndGravity();

            // Horizontal and vertical movement are combined into ONE Move call.
            // Calling Move twice per frame made isGrounded unreliable,
            // which is why the jump sometimes didn't fire.
            move.y = velocity.y;
            controller.Move(move * Time.deltaTime);

            // Stop rising if we bump our head on a ceiling
            if ((controller.collisionFlags & CollisionFlags.Above) != 0 && velocity.y > 0f)
            {
                velocity.y = 0f;
            }
        }

        void Look()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Rotate player left and right
            transform.Rotate(Vector3.up * mouseX);

            // Rotate camera up and down
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        Vector3 GetMoveDirection()
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            Vector3 direction = transform.right * moveX + transform.forward * moveZ;

            // Stops diagonal movement being faster than straight movement
            return Vector3.ClampMagnitude(direction, 1f);
        }

        void HandleJumpAndGravity()
        {
            // isGrounded comes from last frame's single Move call, so it's reliable
            if (controller.isGrounded)
            {
                lastGroundedTime = Time.time;

                // Small downward push keeps the controller stuck to the ground
                if (velocity.y < 0f)
                {
                    velocity.y = -2f;
                }
            }

            // Remember when jump was pressed (jump buffering)
            if (Input.GetButtonDown("Jump"))
            {
                lastJumpPressedTime = Time.time;
            }

            bool recentlyGrounded = Time.time - lastGroundedTime <= coyoteTime;
            bool jumpRecentlyPressed = Time.time - lastJumpPressedTime <= jumpBufferTime;

            if (recentlyGrounded && jumpRecentlyPressed)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

                // Clear both timers so one press = one jump (no double jumps)
                lastJumpPressedTime = -1f;
                lastGroundedTime = -1f;
            }

            // Gravity: heavier when falling, and when jump is released early
            float currentGravity = gravity;

            if (velocity.y < 0f)
            {
                currentGravity *= fallMultiplier;
            }
            else if (velocity.y > 0f && !Input.GetButton("Jump"))
            {
                currentGravity *= lowJumpMultiplier;
            }

            velocity.y += currentGravity * Time.deltaTime;
        }
    }
}
