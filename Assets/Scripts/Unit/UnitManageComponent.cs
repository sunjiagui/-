using Fantasy;
using Fantasy.Entitas;
using Fantasy.Network;
using ns;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.UI.CanvasScaler;

namespace Lockstep.Client
{
    /// <summary>
    /// 客户端的单位档案卡。只存数据，不参与逻辑计算。
    /// View 留给表现层（预制体实例），现在可以先空着。
    /// </summary>
    public sealed class Unit:Entity
    {
        public long UnitId;
        public string UserName;
        public bool IsSelf;
        public GameObject View;//做一个玩家生成器用resource，客户端加入之后创建出来为其赋值
        public Vector3 SpawnPosition;

        public override string ToString()
        {
            return $"{UnitId} {UserName} {(IsSelf ? "(自己)" : "")}";
        }
    }

    /// <summary>
    /// 客户端这边的花名册镜像。
    /// 注意：这里的数据只有一个来源——服务端的 G2C_UnitJoin。
    /// 客户端不往里面加人、不删人、不改名字，外面也没有任何写接口。
    /// </summary>
    public sealed class UnitManageComponent : Entity
    {
        private Dictionary<long, Unit> _units = new Dictionary<long, Unit>();

        /// <summary>自己那个单位的 Id，由进游戏回包告知</summary>
        public long SelfUnitId { get; private set; }

        public Unit self;
        private bool _selfIdAssigned;

        /// <summary>
        /// 每个客户端设置自己的身份
        /// </summary>
        public void SetSelf(long unitId)
        {
            SelfUnitId = unitId;
            _selfIdAssigned = true;
            TrySetSelf();
        }

        private void TrySetSelf()
        {
            if (!_selfIdAssigned || !_units.TryGetValue(SelfUnitId, out Unit unit))
            {
                return;
            }

            self = unit;
            self.IsSelf = true;
            if (self.GetComponent<ClientCommandCollect>() == null)
            {
                self.AddComponent<ClientCommandCollect>();
            }
        }
        public Unit GetSelf()
        {
            return self;
        }
        /// <summary>
        /// 每当一个客户端连接服务器，服务端就会下发名单之后客户端进行对齐
        /// </summary>
        public void ClientAdd(Session session , G2C_UnitJoin message)
        {
            
            foreach (var item in message.Units)
            {
                // 核心判断：本地字典没有这个UnitId，才执行创建逻辑
                if (_units.ContainsKey(item.UnitId))
                {
                    continue;
                }

                Unit unit = Create<Unit>(session.Scene);
                unit.UnitId = item.UnitId;
                unit.UserName = item.UserName;
                unit.SpawnPosition = new Vector3(item.SpawnX / 10000f, item.SpawnY / 10000f, item.SpawnZ / 10000f);
                unit.View = PlayerCreate.Instance.CreatePlayer(unit.SpawnPosition);
                unit.AddComponent<ClientMoveLogicComponent>();
                unit.AddComponent<ClientMoveViewComponent>();
                var moveLogic = unit.GetComponent<ClientMoveLogicComponent>();
                var moveView = unit.GetComponent<ClientMoveViewComponent>();
                moveLogic.LogicPosition = unit.SpawnPosition;
                moveLogic.TargetPosition = unit.SpawnPosition;
                moveView.TargetPosition = unit.SpawnPosition;
                moveView.Owner = unit;
                moveView.Logic = moveLogic;
                _units.Add(unit.UnitId, unit);
            }
            TrySetSelf();
        }


        public void ClientOff(G2C_UnitOff message, Session session)
        {
            HashSet<long> serverValidIds = new();
            foreach (var item in message.Units)
            {
                serverValidIds.Add(item.UnitId);
            }

            // 2. Where条件：找出【客户端存在，但是服务端名单里没有】的unit，就是需要删掉的
            var needRemoveList = _units.Where(kv => !serverValidIds.Contains(kv.Key)).ToList();

            // 3. 遍历销毁+从字典移除（Fantasy Entity一定要Dispose！不然内存泄漏）
            foreach (var kv in needRemoveList)
            {
                GameObject.Destroy(kv.Value.View);
                kv.Value.Dispose();
                _units.Remove(kv.Key);
            }
            
        }

        public Unit[] GetAllUnits()
        {
            return _units.Values.ToArray();
        }


        /// <summary>
        /// 只在生命周期节点清空（挂载、断线重连），不用于业务数据修正
        /// </summary>
        public void Clear()
        {
            foreach (var unit in _units.Values)
            {
                if (unit.View != null) GameObject.Destroy(unit.View);
                unit.Dispose();
            }
            _units.Clear();
            self = null;
            SelfUnitId = 0;
            _selfIdAssigned = false;
        }
    }
}
