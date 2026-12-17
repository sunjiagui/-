using Fantasy;
using Fantasy.Entitas;
using Fantasy.Entitas.Interface;
using Lockstep.Client;
using TMPro;
using UnityEngine;

namespace ns
{
    sealed class MoveViewAwake : AwakeSystem<ClientMoveViewComponent>
    {
        protected override void Awake(ClientMoveViewComponent self)
        {
            self.TargetPosition = PlayerCreate.Instance.StartPoint.position;
        }
    }
    sealed class MoveViewUpdate : UpdateSystem<ClientMoveViewComponent>
    {
        protected override void Update(ClientMoveViewComponent self)
        {
            self.UpdateView(Time.deltaTime);
        }
    }

    /// <summary>
    /// Presents the current predicted/corrected logic position. Render motion never feeds back into simulation state.
    /// </summary>
    public sealed class ClientMoveViewComponent : Entity
    {
        public Unit Owner;
        public ClientMoveLogicComponent Logic;
        public float CatchUpSpeed = 60f;
        public float SnapDistance = 0.02f;
        public Vector3 TargetPosition;
        public bool HasTarget;
        public float Speed = 30f;

        public void ApplyCommand(UnitFrameCommand command)
        {
            TargetPosition = new Vector3(
                command.X / 10000f,
                command.Y / 10000f,
                command.Z / 10000f);
            HasTarget = true;
        }

        public void UpdateView(float deltaTime)
        {
            if (Owner == null || Owner.View == null || Logic == null) return;
            Transform tf = Owner.View.transform;
            Vector3 target = Logic.LogicPosition;
            tf.position = Vector3.MoveTowards(tf.position, target, CatchUpSpeed * deltaTime);
            if ((target - tf.position).sqrMagnitude <= SnapDistance * SnapDistance)
            {
                tf.position = target;
            }


        }

        public void SnapToLogicPosition()
        {
            if (Owner != null && Owner.View != null && Logic != null)
            {
                Owner.View.transform.position = Logic.LogicPosition;
                TargetPosition = Logic.LogicPosition;
                HasTarget = false;
            }
        }
    }
}
