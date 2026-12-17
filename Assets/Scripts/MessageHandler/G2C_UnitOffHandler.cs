using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using Fantasy.Network.Interface;
using Lockstep.Client;
namespace ns
{
    ///<summary>
    ///
    ///</summary>
    public class G2C_UnitOffHandler : Message<G2C_UnitOff>
    {
        protected override async FTask Run(Session session, G2C_UnitOff message)
        {
            ReplayManager.Instance?.CollectLeaveRoster(message);
            session.Scene.GetComponent<UnitManageComponent>().ClientOff(message, session);

            await FTask.CompletedTask;
        }
    }
}

