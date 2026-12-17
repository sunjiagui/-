using System.Runtime.CompilerServices;
using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using System.Collections.Generic;
#pragma warning disable CS8618
namespace Fantasy
{
   public static class NetworkProtocolHelper
   {
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2G_TestMessage(this Session session, C2G_TestMessage C2G_TestMessage_message)
		{
			session.Send(C2G_TestMessage_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2G_TestMessage(this Session session, string tag)
		{
			using var C2G_TestMessage_message = Fantasy.C2G_TestMessage.Create();
			C2G_TestMessage_message.Tag = tag;
			session.Send(C2G_TestMessage_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_TestResponse> C2G_TestRequest(this Session session, C2G_TestRequest C2G_TestRequest_request)
		{
			return (G2C_TestResponse)await session.Call(C2G_TestRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_TestResponse> C2G_TestRequest(this Session session, string tag)
		{
			using var C2G_TestRequest_request = Fantasy.C2G_TestRequest.Create();
			C2G_TestRequest_request.Tag = tag;
			return (G2C_TestResponse)await session.Call(C2G_TestRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_EnterGameResponse> C2G_EnterGameRequest(this Session session, C2G_EnterGameRequest C2G_EnterGameRequest_request)
		{
			return (G2C_EnterGameResponse)await session.Call(C2G_EnterGameRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_EnterGameResponse> C2G_EnterGameRequest(this Session session, string name, int spawnX, int spawnY, int spawnZ)
		{
			using var C2G_EnterGameRequest_request = Fantasy.C2G_EnterGameRequest.Create();
			C2G_EnterGameRequest_request.Name = name;
			C2G_EnterGameRequest_request.SpawnX = spawnX;
			C2G_EnterGameRequest_request.SpawnY = spawnY;
			C2G_EnterGameRequest_request.SpawnZ = spawnZ;
			return (G2C_EnterGameResponse)await session.Call(C2G_EnterGameRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_UnitJoin(this Session session, G2C_UnitJoin G2C_UnitJoin_message)
		{
			session.Send(G2C_UnitJoin_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_UnitJoin(this Session session, List<_Unit> units, int effectiveFrameID)
		{
			using var G2C_UnitJoin_message = Fantasy.G2C_UnitJoin.Create();
			G2C_UnitJoin_message.Units = units;
			G2C_UnitJoin_message.EffectiveFrameID = effectiveFrameID;
			session.Send(G2C_UnitJoin_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_UnitOff(this Session session, G2C_UnitOff G2C_UnitOff_message)
		{
			session.Send(G2C_UnitOff_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_UnitOff(this Session session, List<_Unit> units, int effectiveFrameID)
		{
			using var G2C_UnitOff_message = Fantasy.G2C_UnitOff.Create();
			G2C_UnitOff_message.Units = units;
			G2C_UnitOff_message.EffectiveFrameID = effectiveFrameID;
			session.Send(G2C_UnitOff_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_FrameMessage(this Session session, G2C_FrameMessage G2C_FrameMessage_message)
		{
			session.Send(G2C_FrameMessage_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_FrameMessage(this Session session, List<OneFrameAllUnitCommands> command, int serverFrameID)
		{
			using var G2C_FrameMessage_message = Fantasy.G2C_FrameMessage.Create();
			G2C_FrameMessage_message.Command = command;
			G2C_FrameMessage_message.ServerFrameID = serverFrameID;
			session.Send(G2C_FrameMessage_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2G_FrameMessage(this Session session, C2G_FrameMessage C2G_FrameMessage_message)
		{
			session.Send(C2G_FrameMessage_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2G_FrameMessage(this Session session, UnitFrameCommand command, int lastProcessedFrameID)
		{
			using var C2G_FrameMessage_message = Fantasy.C2G_FrameMessage.Create();
			C2G_FrameMessage_message.Command = command;
			C2G_FrameMessage_message.LastProcessedFrameID = lastProcessedFrameID;
			session.Send(C2G_FrameMessage_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_ClientQuitResponse> C2G_ClientQuit(this Session session, C2G_ClientQuit C2G_ClientQuit_request)
		{
			return (G2C_ClientQuitResponse)await session.Call(C2G_ClientQuit_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_ClientQuitResponse> C2G_ClientQuit(this Session session, long unitID)
		{
			using var C2G_ClientQuit_request = Fantasy.C2G_ClientQuit.Create();
			C2G_ClientQuit_request.UnitID = unitID;
			return (G2C_ClientQuitResponse)await session.Call(C2G_ClientQuit_request);
		}

   }
}