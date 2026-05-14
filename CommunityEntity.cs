using System;
using ConVar;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001A5 RID: 421
public class CommunityEntity : global::PointEntity
{
	// Token: 0x06001DF3 RID: 7667 RVA: 0x000BA240 File Offset: 0x000B8440
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CommunityEntity.OnRpcMessage", 0))
		{
			if (rpc == 2271099967U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DragRPC ");
				}
				using (TimeWarning.New("DragRPC", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.DragRPC(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DragRPC", true);
					}
				}
				return true;
			}
			if (rpc == 3687934507U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DropRPC ");
				}
				using (TimeWarning.New("DropRPC", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.DropRPC(rpc3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in DropRPC", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x000BA4BC File Offset: 0x000B86BC
	public override void InitShared()
	{
		if (base.isServer)
		{
			global::CommunityEntity.ServerInstance = this;
		}
		else
		{
			global::CommunityEntity.ClientInstance = this;
		}
		base.InitShared();
	}

	// Token: 0x06001DF5 RID: 7669 RVA: 0x000BA4DC File Offset: 0x000B86DC
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			global::CommunityEntity.ServerInstance = null;
			return;
		}
		global::CommunityEntity.ClientInstance = null;
	}

	// Token: 0x06001DF6 RID: 7670 RVA: 0x000BA4FC File Offset: 0x000B86FC
	[global::BaseEntity.RPC_Server]
	public void DragRPC(global::BaseEntity.RPCMessage rpc)
	{
		string name = rpc.read.String(256, false);
		Vector3 position = rpc.read.Vector3();
		global::CommunityEntity.DraggablePositionSendType type = (global::CommunityEntity.DraggablePositionSendType)rpc.read.Int32();
		this.Hook_DragRPC(rpc.player, name, position, type);
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x000BA544 File Offset: 0x000B8744
	private void Hook_DragRPC(global::BasePlayer player, string name, Vector3 position, global::CommunityEntity.DraggablePositionSendType type)
	{
		Interface.CallHook("OnCuiDraggableDrag", player, name, position, type);
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x000BA560 File Offset: 0x000B8760
	[global::BaseEntity.RPC_Server]
	public void DropRPC(global::BaseEntity.RPCMessage rpc)
	{
		string draggedName = rpc.read.String(256, false);
		string draggedSlot = rpc.read.String(256, false);
		string swappedName = rpc.read.String(256, false);
		string swappedSlot = rpc.read.String(256, false);
		this.Hook_DropRPC(rpc.player, draggedName, draggedSlot, swappedName, swappedSlot);
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x000BA5C8 File Offset: 0x000B87C8
	private void Hook_DropRPC(global::BasePlayer player, string draggedName, string draggedSlot, string swappedName, string swappedSlot)
	{
		Interface.CallHook("OnCuiDraggableDrop", player, draggedName, draggedSlot, swappedName, swappedSlot);
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x000BA5DC File Offset: 0x000B87DC
	public void SendCustomVitals(global::BasePlayer player, CustomVitals vitals)
	{
		base.ClientRPC(global::RpcTarget.Player("RPC_UpdateVitals", player), vitals);
	}

	// Token: 0x04000E7A RID: 3706
	public static global::CommunityEntity ServerInstance;

	// Token: 0x04000E7B RID: 3707
	public static global::CommunityEntity ClientInstance;

	// Token: 0x04000E7C RID: 3708
	public GameObject[] OverallPanels;

	// Token: 0x04000E7D RID: 3709
	public Canvas[] AllCanvases;

	// Token: 0x020001A6 RID: 422
	private class Countdown : MonoBehaviour
	{
		// Token: 0x04000E7E RID: 3710
		public string command = "";

		// Token: 0x04000E7F RID: 3711
		public float endTime;

		// Token: 0x04000E80 RID: 3712
		public float startTime;

		// Token: 0x04000E81 RID: 3713
		public float step = 1f;

		// Token: 0x04000E82 RID: 3714
		public float interval = 1f;

		// Token: 0x04000E83 RID: 3715
		public global::CommunityEntity.Countdown.TimerFormat timerFormat;

		// Token: 0x04000E84 RID: 3716
		public string numberFormat = "0.####";

		// Token: 0x04000E85 RID: 3717
		public bool destroyIfDone = true;

		// Token: 0x020001A7 RID: 423
		public enum TimerFormat
		{
			// Token: 0x04000E87 RID: 3719
			None,
			// Token: 0x04000E88 RID: 3720
			SecondsHundreth,
			// Token: 0x04000E89 RID: 3721
			MinutesSeconds,
			// Token: 0x04000E8A RID: 3722
			MinutesSecondsHundreth,
			// Token: 0x04000E8B RID: 3723
			HoursMinutes,
			// Token: 0x04000E8C RID: 3724
			HoursMinutesSeconds,
			// Token: 0x04000E8D RID: 3725
			HoursMinutesSecondsMilliseconds,
			// Token: 0x04000E8E RID: 3726
			HoursMinutesSecondsTenths,
			// Token: 0x04000E8F RID: 3727
			DaysHoursMinutes,
			// Token: 0x04000E90 RID: 3728
			DaysHoursMinutesSeconds,
			// Token: 0x04000E91 RID: 3729
			Custom
		}
	}

	// Token: 0x020001A8 RID: 424
	public enum DraggablePositionSendType
	{
		// Token: 0x04000E93 RID: 3731
		NormalizedScreen,
		// Token: 0x04000E94 RID: 3732
		NormalizedParent,
		// Token: 0x04000E95 RID: 3733
		Relative,
		// Token: 0x04000E96 RID: 3734
		RelativeAnchor
	}

	// Token: 0x020001A9 RID: 425
	private class FadeOut : MonoBehaviour
	{
		// Token: 0x04000E97 RID: 3735
		public float duration;
	}
}
