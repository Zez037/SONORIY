using System;
namespace Sonoria
{
    public static class CombatRules
    {
        public static float Damage(float baseDamage, int previousElement, int currentElement)
        {
            if (float.IsNaN(baseDamage) || float.IsInfinity(baseDamage) || baseDamage < 0)
                throw new ArgumentOutOfRangeException(nameof(baseDamage));
            if (currentElement < 0 || currentElement > 3 || previousElement < -1 || previousElement > 3)
                throw new ArgumentOutOfRangeException(nameof(currentElement));
            return previousElement >= 0 && previousElement != currentElement ? baseDamage * 1.65f : baseDamage;
        }
        public static bool BossUnlocked(int beacons, int kills) => (beacons & 7) == 7 && kills >= 6;
    }
}
