using UnityEngine;
using UnityEngine.UI;
using Point = System.Numerics.Vector2;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using FingerTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
#endif

namespace Sonoria
{
    [DefaultExecutionOrder(-300)]
    public sealed class StageInput : MonoBehaviour
    {
        public RawImage pad, knob, jump;
        readonly TouchRouter router = new TouchRouter();
        Rect safe;
        public Vector2 Move { get; private set; }
        public Vector2 Turn { get; private set; }
        public bool Jump { get; private set; }

        void OnEnable()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            EnhancedTouchSupport.Enable();
#else
            Input.multiTouchEnabled = true;
            Input.simulateMouseWithTouches = false;
#endif
            Application.targetFrameRate = SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize < 4000 ? 30 : 60;
            Layout();
            ResetPointers();
        }

        void OnDisable()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            EnhancedTouchSupport.Disable();
#endif
            ResetPointers();
        }

        void OnApplicationPause(bool paused) { if (paused) ResetPointers(); }
        void OnApplicationFocus(bool focused) { if (!focused) ResetPointers(); }

        void ResetPointers()
        {
            router.Clear();
            Turn = Move = Vector2.zero;
            Jump = false;
            Draw();
        }

        void Layout()
        {
            safe = Screen.safeArea;
            if (safe.width < 1 || safe.height < 1) safe = new Rect(0, 0, Screen.width, Screen.height);
            router.Resize(safe.width, safe.height);
            pad.rectTransform.sizeDelta = Vector2.one * router.BaseSize;
            knob.rectTransform.sizeDelta = Vector2.one * router.KnobSize;
            jump.rectTransform.sizeDelta = Vector2.one * router.JumpSize;
        }

        Point Local(Vector2 p) => new Point(p.x - safe.xMin, p.y - safe.yMin);
        Vector2 ScreenPoint(Point p) => new Vector2(p.X + safe.xMin, p.Y + safe.yMin);

        void Draw()
        {
            pad.rectTransform.anchoredPosition = ScreenPoint(router.Center);
            knob.rectTransform.anchoredPosition = ScreenPoint(router.Knob);
            jump.rectTransform.anchoredPosition = ScreenPoint(router.JumpCenter);
            pad.color = knob.color = new Color(1, 1, 1, router.MovingStick ? 1 : .76f);
            jump.color = router.JumpHeld ? new Color(.54f, 1, .96f) : Color.white;
            jump.rectTransform.localScale = Vector3.one * (router.JumpHeld ? .9f : 1);
        }

        void PointerDown(int id, Vector2 position)
        {
            if (GameHud.Current && GameHud.Current.Blocks(position)) return;
            router.Down(id, Local(position));
        }

        void Update()
        {
            if (Screen.safeArea != safe) Layout();
            router.BeginFrame();
            if (GameHud.Current && GameHud.Current.game.Paused) { ResetPointers(); return; }
            Vector2 keys = Vector2.zero;
            bool space = false;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            foreach (var touch in FingerTouch.activeTouches)
            {
                int id = touch.touchId;
                if (touch.began) PointerDown(id, touch.screenPosition);
                else if (touch.ended) router.Up(id);
                else router.Drag(id, Local(touch.screenPosition));
            }
#if UNITY_EDITOR
            var k = Keyboard.current;
            if (k != null)
            {
                keys = new Vector2(k.dKey.ReadValue() - k.aKey.ReadValue(), k.wKey.ReadValue() - k.sKey.ReadValue());
                space = k.spaceKey.wasPressedThisFrame;
            }
            var m = Mouse.current;
            if (m != null) MouseInput(m.position.ReadValue(), m.leftButton.wasPressedThisFrame, m.leftButton.isPressed);
#endif
#else
            for (int i = 0; i < Input.touchCount; i++)
            {
                var touch = Input.GetTouch(i);
                int id = touch.fingerId;
                if (touch.phase == TouchPhase.Began) PointerDown(id, touch.position);
                else if (touch.phase == TouchPhase.Canceled || touch.phase == TouchPhase.Ended) router.Up(id);
                else router.Drag(id, Local(touch.position));
            }
#if UNITY_EDITOR
            keys = new Vector2((Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0),
                (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0));
            space = Input.GetKeyDown(KeyCode.Space);
            MouseInput(Input.mousePosition, Input.GetMouseButtonDown(0), Input.GetMouseButton(0));
#endif
#endif
            Move = Vector2.ClampMagnitude(new Vector2(router.Move.X, router.Move.Y) + keys, 1);
            Turn = new Vector2(router.Turn.X, router.Turn.Y);
            Jump = router.JumpPressed || space;
            Draw();
        }

#if UNITY_EDITOR
        void MouseInput(Vector2 position, bool down, bool held)
        {
            if (down) PointerDown(-42, position);
            else if (held) router.Drag(-42, Local(position));
            else router.Up(-42);
        }
#endif
    }
}
