// -----------------------------------------------------------------------
// <copyright file="CommonExtensions.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Extensions
{
    using UnityEngine;

    /// <summary>
    /// A set of extensions for common things.
    /// </summary>
    public static class CommonExtensions
    {
        /// <summary>
        /// Modify the curve with the amount used.
        /// </summary>
        /// <param name="curve">The AnimationCurve to modify.</param>
        /// <param name="amount">The multiplier number.</param>
        /// <returns>The new modfied curve.</returns>
        public static AnimationCurve Multiply(this AnimationCurve curve, float amount)
        {
            Keyframe[] keys = curve.keys;
            for (int i = 0; i < keys.Length; i++)
                keys[i].value *= amount;

            curve.keys = keys;
            return curve;
        }

        /// <summary>
        /// Modify the curve with the amount used.
        /// </summary>
        /// <param name="curve">The AnimationCurve to mofify.</param>
        /// <param name="amount">The add number.</param>
        /// <returns>The new modfied curve.</returns>
        public static AnimationCurve Add(this AnimationCurve curve, float amount)
        {
            Keyframe[] keys = curve.keys;
            for (int i = 0; i < keys.Length; i++)
                keys[i].value += amount;

            curve.keys = keys;
            return curve;
        }
    }
}