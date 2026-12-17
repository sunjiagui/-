using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using Fantasy.Network.Interface;
using Lockstep.Client;
using UnityEngine;

namespace ns
{
    /// <summary>
    /// 服务端广播下来的房间名单，客户端收到后重建自己的 Unit 列表
    /// </summary>
    public class G2C_UnitJoinHandler : Message<G2C_UnitJoin>
    {
        protected override async FTask Run(Session session, G2C_UnitJoin message)
        {
            ReplayManager.Instance?.CollectJoinRoster(message);
            session.Scene.GetComponent<UnitManageComponent>().ClientAdd(session, message);

            await FTask.CompletedTask;
        }
    }
}

