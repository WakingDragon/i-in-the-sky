using BP.Core.Foundation.Pooling;
using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// need bool for 'if has payload'
    /// Need to follow ILaunchNotifier to start timer IfHasPayload
    /// track rb Y position in lateupdate and then: request targets, use launcher
    /// </summary>
    public class Splitter : MonoBehaviour, ITerminationEffect, ISalvoCardConsumer
    {
        private bool hasPayload = false;
        private bool isActive = false;
        private float splitAtY;
        private List<MissileCard> payload;
        private IProjectileMover mover;
        private ILaunchNotifier launchNotifier;

        public TerminationReason TriggerReason => TerminationReason.Intercepted;

        #region lifecycle
        private void Awake()
        {
            mover = GetComponent<IProjectileMover>();
            launchNotifier = GetComponent<ILaunchNotifier>();
            launchNotifier.Launched += Activate;
        }

        private void OnDisable()
        {
            isActive = false;
        }
        #endregion

        public void InjectAmmoCard(ISalvoAmmo card)
        {
            if (card is not SplitCard) return;
            var splitCard = (SplitCard)card;
            if (splitCard.PayloadCount < 1) return;

            splitAtY = splitCard.DeployAltitude;
            payload = splitCard.Payload;
            hasPayload = true;
        }

        private void Activate() => isActive = true;

        private void LateUpdate()
        {
            if (!isActive) return;
            var y = mover.Altitude;
            if (y <= splitAtY) Split();
        }

        private void Split()
        {
            //need reference to the armoury or controller to launch the missiles
            //this would be a good point to make a static/generic 'SalvoLauncher' that launch anything from single AoE to missiles salvo to anything else
        }

        public void ApplyTerminationEffect(TerminationContext ctx)
        {
            //return unspent payload to attack controller to repurpose to new salvo - this is already within a single salvo size so should just be a straight addition to the queue for the armoury/controller
            Debug.Log($"return payload to enemy armoury");
        }
    }
}
