namespace Exiled.Events.Patches.Fixes
{
    using HarmonyLib;

    using PlayerRoles.Ragdolls;

    using UnityEngine;

    /// <summary>
    /// Fixes ragdolls having some unity component running server-side when it shouldn't.
    /// </summary>
    /// <remarks>Thank you to EVE for writing the patch.</remarks>
    [HarmonyPatch(typeof(BasicRagdoll), nameof(BasicRagdoll.Start))]
    public class FixRagdollPerformance
    {
        private static void Postfix([HarmonyArgument("__instance")] BasicRagdoll instance)
        {
            foreach (SkinnedMeshRenderer skinnedMeshRenderer in instance.GetComponentsInChildren<SkinnedMeshRenderer>())
                skinnedMeshRenderer.enabled = false;
        }
    }
}