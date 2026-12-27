using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public class AreaEffect : MonoBehaviour
    {
        public AoeData Data { get; private set; }
        public AoeState State = AoeState.Packed;
        private AoeSensor sensor;
        private AoeDamageDoer damagerDoer;
        private AoeVFX vfx;
        private Transform t;
        private Repacker repacker;

        //tick
        private bool isActive = false;
        private float elapsedTime;

        //radius
        private float r;

        public void SetData(AoeData data)
        {
            Data = data;
        }

        public void Prepare()
        {
            State = AoeState.Preparing;
            t = transform;
            if (sensor == null) sensor = GetComponent<AoeSensor>();
            if (repacker == null) repacker = new Repacker(t);
            if (damagerDoer == null) damagerDoer = new AoeDamageDoer(Data.Damage); //Issue - this will not update with new dmgs if we introduce upgrades
            if (vfx == null) vfx = GetComponent<AoeVFX>();
            vfx.SetData(Data);
            sensor.Initialise();
        }

        public void Deploy()
        {
            State = AoeState.Detonating;
            gameObject.SetActive(true);
            sensor.Activate();
            isActive = true;
            vfx.Activate(Data.StartRadius);
            //transmit dmg to each thing within range
        }

        private void FixedUpdate()
        {
            if (!isActive) return;

            float dt = Time.deltaTime;
            elapsedTime += dt;
            if(elapsedTime >= Data.Lifespan)
            {
                FinishCycle();
                return;
            }

            Vector3 pos = t.position;
            r = AoeRadiusCalculator.EvaluateRadius(
                elapsedTime,
                Data.Lifespan,
                Data.StartRadius,
                Data.MaxRadius,
                Data.Curve
                );

            var sphere = new HitSphere(pos, r);
            vfx.AdjustSphereScale(r);
            var targetsFound = sensor.CheckTargets(dt, sphere);
            if (targetsFound.Count > 0) DestroyTargets(targetsFound);            
        }

        private void DestroyTargets(List<IEnemyOrdnance> targets)
        {
            foreach(var target in targets)
            {
                damagerDoer.DoDamage(target.GameObject);
            }
        }

        private void FinishCycle()
        {
            isActive = false;
            damagerDoer = null;

            Repack();
        }

        private void Repack()
        {
            State = AoeState.Packing;
            elapsedTime = 0f;
            repacker.Repack();
            State = AoeState.Packed;
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;
            Gizmos.color = Color.rebeccaPurple;
            Gizmos.DrawWireSphere(t.position, r);
        }
    }
}
