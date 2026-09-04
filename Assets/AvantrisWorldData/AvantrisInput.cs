using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Avantris
{
    /// <summary>
    /// Universal input adapter that supports both New Input System (UnityEngine.InputSystem)
    /// and Legacy Input Manager (UnityEngine.Input) with zero runtime exceptions.
    /// </summary>
    public static class AvantrisInput
    {
        public static bool GetKeyDown(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                switch (key)
                {
                    case KeyCode.W: return kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame;
                    case KeyCode.S: return kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame;
                    case KeyCode.A: return kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame;
                    case KeyCode.D: return kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame;
                    case KeyCode.Q: return kb.qKey.wasPressedThisFrame;
                    case KeyCode.E: return kb.eKey.wasPressedThisFrame;
                    case KeyCode.R: return kb.rKey.wasPressedThisFrame;
                    case KeyCode.G: return kb.gKey.wasPressedThisFrame;
                    case KeyCode.M: return kb.mKey.wasPressedThisFrame;
                    case KeyCode.F: return kb.fKey.wasPressedThisFrame;
                    case KeyCode.Space: return kb.spaceKey.wasPressedThisFrame;
                    case KeyCode.LeftShift: return kb.leftShiftKey.wasPressedThisFrame;
                    case KeyCode.Escape: return kb.escapeKey.wasPressedThisFrame;
                    case KeyCode.Backspace: return kb.backspaceKey.wasPressedThisFrame;
                    case KeyCode.Tab: return kb.tabKey.wasPressedThisFrame;
                    case KeyCode.Return: return kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame;
                    case KeyCode.KeypadEnter: return kb.numpadEnterKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame;
                    case KeyCode.LeftBracket: return kb.leftBracketKey.wasPressedThisFrame;
                    case KeyCode.RightBracket: return kb.rightBracketKey.wasPressedThisFrame;
                    case KeyCode.UpArrow: return kb.upArrowKey.wasPressedThisFrame;
                    case KeyCode.DownArrow: return kb.downArrowKey.wasPressedThisFrame;
                    case KeyCode.LeftArrow: return kb.leftArrowKey.wasPressedThisFrame;
                    case KeyCode.RightArrow: return kb.rightArrowKey.wasPressedThisFrame;
                    case KeyCode.Alpha1: case KeyCode.Keypad1: return kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame;
                    case KeyCode.Alpha2: case KeyCode.Keypad2: return kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame;
                    case KeyCode.Alpha3: case KeyCode.Keypad3: return kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame;
                    case KeyCode.Alpha4: case KeyCode.Keypad4: return kb.digit4Key.wasPressedThisFrame || kb.numpad4Key.wasPressedThisFrame;
                    case KeyCode.Alpha5: case KeyCode.Keypad5: return kb.digit5Key.wasPressedThisFrame || kb.numpad5Key.wasPressedThisFrame;
                    case KeyCode.Alpha6: case KeyCode.Keypad6: return kb.digit6Key.wasPressedThisFrame || kb.numpad6Key.wasPressedThisFrame;
                    case KeyCode.Alpha7: case KeyCode.Keypad7: return kb.digit7Key.wasPressedThisFrame || kb.numpad7Key.wasPressedThisFrame;
                    case KeyCode.Alpha8: case KeyCode.Keypad8: return kb.digit8Key.wasPressedThisFrame || kb.numpad8Key.wasPressedThisFrame;
                    case KeyCode.Alpha9: case KeyCode.Keypad9: return kb.digit9Key.wasPressedThisFrame || kb.numpad9Key.wasPressedThisFrame;
                    case KeyCode.Alpha0: case KeyCode.Keypad0: return kb.digit0Key.wasPressedThisFrame || kb.numpad0Key.wasPressedThisFrame;
                }
            }
#endif
            try { return Input.GetKeyDown(key); } catch { return false; }
        }

        public static bool GetKey(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                switch (key)
                {
                    case KeyCode.W: return kb.wKey.isPressed || kb.upArrowKey.isPressed;
                    case KeyCode.S: return kb.sKey.isPressed || kb.downArrowKey.isPressed;
                    case KeyCode.A: return kb.aKey.isPressed || kb.leftArrowKey.isPressed;
                    case KeyCode.D: return kb.dKey.isPressed || kb.rightArrowKey.isPressed;
                    case KeyCode.Q: return kb.qKey.isPressed;
                    case KeyCode.E: return kb.eKey.isPressed;
                    case KeyCode.R: return kb.rKey.isPressed;
                    case KeyCode.F: return kb.fKey.isPressed;
                    case KeyCode.Space: return kb.spaceKey.isPressed;
                    case KeyCode.LeftShift: return kb.leftShiftKey.isPressed;
                }
            }
#endif
            try { return Input.GetKey(key); } catch { return false; }
        }

        public static bool GetButtonDown(string buttonName)
        {
            if (buttonName == "Jump") return GetKeyDown(KeyCode.Space);
            try { return Input.GetButtonDown(buttonName); } catch { return false; }
        }

        public static bool GetButton(string buttonName)
        {
            if (buttonName == "Jump") return GetKey(KeyCode.Space);
            try { return Input.GetButton(buttonName); } catch { return false; }
        }

        public static bool GetMouseButtonDown(int button)
        {
#if ENABLE_INPUT_SYSTEM
            var m = Mouse.current;
            if (m != null)
            {
                if (button == 0) return m.leftButton.wasPressedThisFrame;
                if (button == 1) return m.rightButton.wasPressedThisFrame;
                if (button == 2) return m.middleButton.wasPressedThisFrame;
            }
#endif
            try { return Input.GetMouseButtonDown(button); } catch { return false; }
        }

        public static bool GetMouseButton(int button)
        {
#if ENABLE_INPUT_SYSTEM
            var m = Mouse.current;
            if (m != null)
            {
                if (button == 0) return m.leftButton.isPressed;
                if (button == 1) return m.rightButton.isPressed;
                if (button == 2) return m.middleButton.isPressed;
            }
#endif
            try { return Input.GetMouseButton(button); } catch { return false; }
        }

        public static float GetAxis(string axisName)
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            var m = Mouse.current;
            if (axisName == "Horizontal" && kb != null)
            {
                float val = 0f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) val += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) val -= 1f;
                return val;
            }
            if (axisName == "Vertical" && kb != null)
            {
                float val = 0f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) val += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) val -= 1f;
                return val;
            }
            if (axisName == "Mouse X" && m != null)
            {
                return m.delta.ReadValue().x * 0.1f;
            }
            if (axisName == "Mouse Y" && m != null)
            {
                return m.delta.ReadValue().y * 0.1f;
            }
#endif
            try { return Input.GetAxis(axisName); } catch { return 0f; }
        }

        public static Vector2 GetMousePosition()
        {
#if ENABLE_INPUT_SYSTEM
            var m = Mouse.current;
            if (m != null) return m.position.ReadValue();
#endif
            try { return Input.mousePosition; } catch { return Vector2.zero; }
        }

        public static string GetInputString()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                string typed = "";
                for (int i = (int)Key.A; i <= (int)Key.Z; i++)
                {
                    if (kb[(Key)i].wasPressedThisFrame)
                    {
                        typed += ((Key)i).ToString();
                    }
                }
                if (!string.IsNullOrEmpty(typed)) return typed;
            }
#endif
            try { return Input.inputString; } catch { return ""; }
        }
    }
}
