using UnityEngine;

namespace Ascension
{
    // Opt an actual encounter actor into Scout observation. A guarded site
    // without a visible actor never implies a specific garrison size.
    [DisallowMultipleComponent]
    public sealed class SiteDefender : MonoBehaviour
    {
        public enum Arm { Swordsman, Archer }
        public Arm arm;
    }
}
