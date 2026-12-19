using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Takes tick from the AoeImpact to manage timing
    /// Checks the list of targets supplied each tick
    /// Measures the distance
    /// </summary>
    public static class AoeRadiusCalculator
    {
        public static float EvaluateRadius(
            float elapsedTime,
            float lifespan,
            float minRadius,
            float maxRadius,
            AnimationCurve curve)
        {
            float progress = Mathf.Clamp01(elapsedTime / lifespan);
            float curveValue = curve.Evaluate(progress);

            return Mathf.Lerp(
                minRadius,
                maxRadius,
                curveValue
            );
        }

    }
}
