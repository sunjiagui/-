using Fantasy;
using Fantasy.Entitas;
using Fantasy.Network;
using Lockstep.Client;
using System.Linq;
using UnityEngine;

namespace ns
{
	/// <summary>
	/// Applies server-authoritative logical frames and catches up from retained history.
	/// </summary>
	public class FSManagerComment : Entity
	{
		public const float LogicDeltaTime = 1f / 15f;
		public int FrameID { get; private set; }
		private readonly ClientPredictionManager _prediction = new();

		public void SetInitialFrame(int frameID)
		{
			// FrameID is zero for a new client. Do not rewind if a frame arrived before the RPC response.
			if (FrameID == 0 && frameID > 0)
			{
				FrameID = frameID;
			}
			_prediction.SetInitialFrame(FrameID);
		}

		public void AdvancePrediction(float elapsed)
		{
			Unit[] units = Scene.GetComponent<UnitManageComponent>()?.GetAllUnits();
			_prediction.Advance(elapsed, FrameID, units);
		}

		//每次用户按下都会产生预测指令存本地   并且发送给服务器  帧ID 指令信息（指令信息，预期帧）
		public void SubmitLocalCommand(long unitId, Vector3 target)
		{
			var command = _prediction.CreatePredictedInput(unitId, target);
			var message = C2G_FrameMessage.Create();
			message.LastProcessedFrameID = FrameID;
			message.Command = command;
			Scene.Session.Send(message);
		}


		//按服务端帧序推进逻辑；渲染位置由 ClientMoveViewComponent 单独跟随。
		public void DoServeCommand(G2C_FrameMessage message, Session session)
		{
            if (message == null || message.Command == null )
			{
				Debug.LogError("收到的帧消息缺少 Command 列表");
				SendAcknowledgement(session);
				return;
			}
			Unit[] units = session.Scene.GetComponent<UnitManageComponent>().GetAllUnits();
			//服务端下发来的客户端缺少的多帧数据（缺多少发多少，没缺就只有一个）
			OneFrameAllUnitCommands[] orderedFrames = message.Command
				.Where(frame => frame != null)
				.OrderBy(frame => frame.FrameID)
				.ToArray();
			var newFrames = new System.Collections.Generic.List<OneFrameAllUnitCommands>();
			int expectedFrameID = FrameID;

			//遍历缺少帧指令
			foreach (var frame in orderedFrames)
			{
				//执行过直接跳过
				if (frame.FrameID <= expectedFrameID)
				{
					continue; 
				}

				//判断中间服务器是否少帧
				if (frame.FrameID != expectedFrameID + 1)
				{
					Debug.LogError($"追帧缺少连续帧：本地={expectedFrameID}，收到={frame.FrameID}，服务器={message.ServerFrameID}");
					break; 
				}

				newFrames.Add(frame);
				expectedFrameID = frame.FrameID;
			}

			int confirmedFrameID = FrameID;
			_prediction.ReconcileFrames(newFrames, units, ref confirmedFrameID);
			FrameID = confirmedFrameID;

			// Acknowledge the last confirmed frame. Inputs are sent immediately when clicked.
			SendAcknowledgement(session);
		}
		private void SendAcknowledgement(Session session)
		{
			var message = C2G_FrameMessage.Create();
			message.LastProcessedFrameID = FrameID;
			session.Send(message);
		}
	}
}
