using Unity.FPS.Game;
using UnityEngine;

namespace Unity.FPS.Gameplay
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [Tooltip("Sensitivity multiplier for moving the camera around")]
        public float LookSensitivity = 1f;

        [Tooltip("Additional sensitivity multiplier for WebGL")]
        public float WebglLookSensitivityMultiplier = 0.25f;

        [Tooltip("Limit to consider an input when using a trigger on a controller")]
        public float TriggerAxisThreshold = 0.4f;

        [Tooltip("Used to flip the vertical input axis")]
        public bool InvertYAxis = false;

        [Tooltip("Used to flip the horizontal input axis")]
        public bool InvertXAxis = false;

        private InputSystem_Actions input;

        void Awake()
        {
            input = new InputSystem_Actions();
        }

        void OnEnable()
        {
            input.Enable();
        }

        void OnDisable()
        {
            input.Disable();
        }

        void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void LateUpdate() { }

        public bool CanProcessInput()
        {
            return Cursor.lockState == CursorLockMode.Locked;
        }

        public Vector3 GetMoveInput()
        {
            if (CanProcessInput())
            {
                // Vector3 move = new Vector3(
                //     Input.GetAxisRaw(GameConstants.k_AxisNameHorizontal),
                //     0f,
                //     Input.GetAxisRaw(GameConstants.k_AxisNameVertical)
                // );

                Vector3 move = new Vector3(
                    input.Player.Move.ReadValue<Vector2>().x,
                    0f,
                    input.Player.Move.ReadValue<Vector2>().y
                );

                // constrain move input to a maximum magnitude of 1, otherwise diagonal movement might exceed the max move speed defined
                move = Vector3.ClampMagnitude(move, 1);

                return move;
            }

            return Vector3.zero;
        }

        public float GetLookInputsHorizontal()
        {
            return GetMouseLookAxis(GameConstants.k_MouseAxisNameHorizontal);
        }

        public float GetLookInputsVertical()
        {
            return GetMouseLookAxis(GameConstants.k_MouseAxisNameVertical);
        }

        public bool GetJumpInputDown()
        {
            if (CanProcessInput())
            {
                // return Input.GetButtonDown(GameConstants.k_ButtonNameJump);
                return input.Player.Jump.WasPressedThisFrame();
            }

            return false;
        }

        public bool GetJumpInputHeld()
        {
            if (CanProcessInput())
            {
                // return Input.GetButton(GameConstants.k_ButtonNameJump);
                return input.Player.Jump.IsPressed();
            }

            return false;
        }

        float GetMouseLookAxis(string mouseInputName)
        {
            if (CanProcessInput())
            {
                // float i = Input.GetAxisRaw(mouseInputName);
                Vector2 lookInput = input.Player.Look.ReadValue<Vector2>();
                float i =
                    mouseInputName == GameConstants.k_MouseAxisNameHorizontal
                        ? lookInput.x
                        : lookInput.y;

                // handle inverting horizontal input
                if (InvertXAxis && mouseInputName == GameConstants.k_MouseAxisNameHorizontal)
                    i *= -1f;

                // handle inverting vertical input
                if (InvertYAxis && mouseInputName == GameConstants.k_MouseAxisNameVertical)
                    i *= -1f;

                // apply sensitivity multiplier
                i *= LookSensitivity;

                // reduce mouse input amount to be equivalent to stick movement
                i *= 0.01f;

                return i;
            }

            return 0f;
        }

        public bool GetCrouchInputDown()
        {
            if (CanProcessInput())
            {
                // return Input.GetButtonDown(GameConstants.k_ButtonNameCrouch);
                return input.Player.Crouch.WasPressedThisFrame();
            }

            return false;
        }

        public bool GetCrouchInputReleased()
        {
            if (CanProcessInput())
            {
                // return Input.GetButtonUp(GameConstants.k_ButtonNameCrouch);
                return input.Player.Crouch.WasReleasedThisFrame();
            }

            return false;
        }

        public bool GetSprintInputHeld()
        {
            if (CanProcessInput())
            {
                // return Input.GetButton(GameConstants.k_ButtonNameSprint);
                return input.Player.Sprint.IsPressed();
            }

            return false;
        }

        public bool GetFireInputDown()
        {
            if (CanProcessInput())
            {
                return input.Player.Attack.WasPressedThisFrame();
            }

            return false;
        }

        public bool GetFireInputHeld()
        {
            if (CanProcessInput())
            {
                return input.Player.Attack.IsPressed();
            }

            return false;
        }

        public bool GetFireInputReleased()
        {
            if (CanProcessInput())
            {
                return input.Player.Attack.WasReleasedThisFrame();
            }

            return false;
        }

        public bool GetSwitchWeaponNextInput()
        {
            if (CanProcessInput())
            {
                return input.Player.Next.WasPressedThisFrame();
            }

            return false;
        }

        public bool GetSwitchWeaponPreviousInput()
        {
            if (CanProcessInput())
            {
                return input.Player.Previous.WasPressedThisFrame();
            }

            return false;
        }

        public bool GetAimInputHeld()
        {
            if (CanProcessInput())
            {
                return input.Player.Aim.IsPressed();
            }
            return false;
        }
    }
}
