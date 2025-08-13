using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 2.5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    
    [Header("Water Resistance")]
    public bool inWater = false;
    public float waterResistance = 0.6f;
    public float waterGravity = -2f;
    public float waterJumpHeight = 1f;
    
    [Header("Mouse Look")]
    public float mouseSensitivity = 100f;
    public Transform playerCamera;
    public float maxLookAngle = 90f;
    
    [Header("Crouch Settings")]
    public float crouchHeight = 0.5f;
    public float standHeight = 2f;
    public float crouchTransitionSpeed = 10f;
    
    [Header("Ground Check")]
    public LayerMask groundMask = 1;
    public float groundDistance = 0.4f;
    
    // Private variables
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isCrouching = false;
    private bool isSprinting = false;
    private bool wasInAir = false;
    private float originalHeight;
    private Vector3 originalCenter;
    private float xRotation = 0f;
    
    // Input variables
    private float horizontalInput;
    private float verticalInput;
    private bool jumpInput;
    private bool crouchInput;
    private bool sprintInput;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        originalHeight = controller.height;
        originalCenter = controller.center;
        
        // Set the Player tag
        gameObject.tag = "Player";
        
        // Lock cursor to center of screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Set camera if not assigned
        if (playerCamera == null)
        {
            playerCamera = Camera.main.transform;
        }
    }
    
    void Update()
    {
        GetInput();
        HandleGroundCheck();
        HandleMovement();
        HandleMouseLook();
        HandleCrouch();
    }
    
    void GetInput()
    {
        // Movement input using new Input System
        horizontalInput = 0f;
        verticalInput = 0f;
        
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) verticalInput += 1f;
            if (Keyboard.current.sKey.isPressed) verticalInput -= 1f;
            if (Keyboard.current.aKey.isPressed) horizontalInput -= 1f;
            if (Keyboard.current.dKey.isPressed) horizontalInput += 1f;
            
            // Action input
            jumpInput = Keyboard.current.spaceKey.wasPressedThisFrame;
            crouchInput = Keyboard.current.cKey.wasPressedThisFrame;
            sprintInput = Keyboard.current.leftShiftKey.isPressed;
        }
    }
    
    void HandleGroundCheck()
    {
        // Check if player is grounded
        bool wasGrounded = isGrounded;
        isGrounded = Physics.CheckSphere(transform.position, groundDistance, groundMask);
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Small negative value to keep grounded
        }
        
        // Play landing sound when player lands
        if (isGrounded && !wasGrounded && wasInAir)
        {
            AudioManager audioManager = AudioManager.Instance;
            if (audioManager != null)
            {
                audioManager.PlaySFX("PlayerLand");
            }
        }
        
        // Track if player was in air
        if (!isGrounded)
        {
            wasInAir = true;
        }
    }
    
    void HandleMovement()
    {
        // Calculate movement direction
        Vector3 move = transform.right * horizontalInput + transform.forward * verticalInput;
        
        // Determine movement speed based on state
        float currentSpeed = walkSpeed;
        
        if (isCrouching)
        {
            currentSpeed = crouchSpeed;
        }
        else if (sprintInput && verticalInput > 0 && !inWater)
        {
            currentSpeed = sprintSpeed;
            isSprinting = true;
        }
        else
        {
            isSprinting = false;
        }
        
        // Apply water resistance
        if (inWater)
        {
            currentSpeed *= waterResistance;
            move *= 0.8f; // Reduce movement in water
        }
        
        // Apply movement
        controller.Move(move * currentSpeed * Time.deltaTime);
        
        // Handle jumping
        if (jumpInput && isGrounded)
        {
            float jumpForce = inWater ? waterJumpHeight : jumpHeight;
            velocity.y = Mathf.Sqrt(jumpForce * -2f * (inWater ? waterGravity : gravity));
            
            // Play jump sound
            AudioManager audioManager = AudioManager.Instance;
            if (audioManager != null)
            {
                audioManager.PlaySFX("PlayerJump");
            }
        }
        
        // Apply gravity
        float currentGravity = inWater ? waterGravity : gravity;
        velocity.y += currentGravity * Time.deltaTime;
        
        // Apply vertical movement
        controller.Move(velocity * Time.deltaTime);
    }
    
    void HandleMouseLook()
    {
        // Get mouse input using new Input System
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
            float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;
            
            // Rotate camera up/down
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            
            // Rotate player left/right
            transform.Rotate(Vector3.up * mouseX);
        }
    }
    
    void HandleCrouch()
    {
        if (crouchInput)
        {
            isCrouching = !isCrouching;
        }
        
        // Smoothly transition between standing and crouching
        float targetHeight = isCrouching ? crouchHeight : originalHeight;
        float targetCenterY = isCrouching ? crouchHeight / 2f : originalCenter.y;
        
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
        controller.center = Vector3.Lerp(controller.center, new Vector3(originalCenter.x, targetCenterY, originalCenter.z), Time.deltaTime * crouchTransitionSpeed);
        
        // Adjust camera position
        if (playerCamera != null)
        {
            float targetCameraY = isCrouching ? crouchHeight - 0.2f : originalHeight - 0.2f;
            Vector3 cameraPos = playerCamera.localPosition;
            cameraPos.y = Mathf.Lerp(cameraPos.y, targetCameraY, Time.deltaTime * crouchTransitionSpeed);
            playerCamera.localPosition = cameraPos;
        }
    }
    
    // Public methods for external control
    public void SetInWater(bool inWater)
    {
        this.inWater = inWater;
    }
    
    public bool IsGrounded()
    {
        return isGrounded;
    }
    
    public bool IsCrouching()
    {
        return isCrouching;
    }
    
    public bool IsSprinting()
    {
        return isSprinting;
    }
    
    public bool IsInWater()
    {
        return inWater;
    }
    
    // Toggle cursor lock (useful for menus)
    public void ToggleCursorLock()
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    
    // Draw gizmos for ground check
    void OnDrawGizmosSelected()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, groundDistance);
    }
}
