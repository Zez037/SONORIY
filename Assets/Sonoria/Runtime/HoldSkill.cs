using UnityEngine;
using UnityEngine.EventSystems;
namespace Sonoria
{
    public sealed class HoldSkill : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public GameSession game;
        public void OnPointerDown(PointerEventData data) { game.SkillHeld = true; game.Skill(); }
        public void OnPointerUp(PointerEventData data) => game.SkillHeld = false;
        public void OnPointerExit(PointerEventData data) => game.SkillHeld = false;
        void OnDisable() { if (game) game.SkillHeld = false; }
    }
}
