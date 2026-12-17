using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using Fantasy.Network.Interface;
using Lockstep.Client;
using ns;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// 接收服务端每个逻辑帧广播下来的操作
/// </summary>
public class G2C_FrameMessageHandler : Message<G2C_FrameMessage>
{
    protected override async FTask Run(Session session, G2C_FrameMessage message)
    {
        //message包含所有的客户端的操作指令
        
        FSManagerComment frameManager = session.Scene.GetComponent<FSManagerComment>();
        frameManager.DoServeCommand(message, session);
        Unit[] units = session.Scene.GetComponent<UnitManageComponent>().GetAllUnits();
        ReplayManager.Instance?.CollectFrames(message, frameManager.FrameID, units);

        await FTask.CompletedTask;
    }
}
