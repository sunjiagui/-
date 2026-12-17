using Fantasy;
using Fantasy.Entitas;
using Fantasy.Entitas.Interface;
using Lockstep.Client;
using UnityEngine;


namespace ns
{
    
    sealed class CommandCollect : UpdateSystem<ClientCommandCollect>
    {
        protected override void Update(ClientCommandCollect self)
        {
            self.Update();
        }
    }

    sealed class CommandInit : AwakeSystem<ClientCommandCollect>
    {
        protected override void Awake(ClientCommandCollect self)
        {
            self.mainCamera = Camera.main;
        }
    }



    ///<summary>
    ///
    ///</summary>
    public class ClientCommandCollect : Entity
	{
        public Camera mainCamera;

        public void Update()
        {
            if (Input.GetMouseButtonDown(0) && mainCamera != null)
            {
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray.origin,ray.direction,out RaycastHit hit,100))
                {
                    Unit self = Scene.GetComponent<UnitManageComponent>()?.GetSelf();
                    if (self == null)
                    {
                        Debug.LogWarning("本地玩家尚未加入，忽略移动输入");
                        return;
                    }

                    Scene.GetComponent<FSManagerComment>()?.SubmitLocalCommand(self.UnitId, hit.point);
                }
            }
        }
	}
}

