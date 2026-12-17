using Fantasy;
using Fantasy.Entitas;
using Fantasy.Entitas.Interface;
using Lockstep.Client;
using UnityEngine;

namespace ns
{
    sealed class MoveLogicAwake : AwakeSystem<ClientMoveLogicComponent>
    {
        protected override void Awake(ClientMoveLogicComponent self)
        {
            self.LogicPosition = PlayerCreate.Instance.StartPoint.position;
            self.TargetPosition = self.LogicPosition;
        }
    }

    /// <summary>
    /// Stores and advances simulation state. This component never reads or writes the rendered Transform.
    /// </summary>
    public sealed class ClientMoveLogicComponent : Entity
    {
        public Vector3 LogicPosition;
        public Vector3 TargetPosition;
        public bool HasTarget;
        public float Speed = 30f;

        public void ApplyCommand(UnitFrameCommand command)
        {
            ApplyCommand(command.CommandType, command.X, command.Y, command.Z);
        }

        public void ApplyCommand(int commandType, int x, int y, int z)
        {
            if (commandType != 1) return;
            TargetPosition = new Vector3(
                x / 10000f,
                y / 10000f,
                z / 10000f);
            HasTarget = true;
        }

        /// <summary>Advance exactly one deterministic logic frame.</summary>
        public void SimulateFrame(float fixedDeltaTime)
        {
            if (!HasTarget) return;

            LogicPosition = Vector3.MoveTowards(LogicPosition, TargetPosition, Speed * fixedDeltaTime);
            if ((TargetPosition - LogicPosition).sqrMagnitude <= 0.0001f)
            {
                LogicPosition = TargetPosition;
                HasTarget = false;
            }
        }
    }
}
