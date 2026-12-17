using UnityEngine;

namespace Ascension.Workshop
{
    // Bind positions are expressed in character space, in units of standing height.
    // There is one immutable asset per outfit. No simulation data is serialized here.
    public sealed class ArtRig : ScriptableObject
    {
        public string[] joints;
        public int[] parents;
        public Vector3[] bind;
        public Mesh[] detail;
    }
}
