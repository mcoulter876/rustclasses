using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Math;
using Network;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000F4A RID: 3914
public class ConnectionQueue
{
	// Token: 0x17000805 RID: 2053
	// (get) Token: 0x060066EC RID: 26348 RVA: 0x00253614 File Offset: 0x00251814
	public int ReservedCount
	{
		get
		{
			return this.reservedSlots.Count;
		}
	}

	// Token: 0x17000806 RID: 2054
	// (get) Token: 0x060066ED RID: 26349 RVA: 0x00253624 File Offset: 0x00251824
	public int Queued
	{
		get
		{
			return this.queue.Count;
		}
	}

	// Token: 0x17000807 RID: 2055
	// (get) Token: 0x060066EE RID: 26350 RVA: 0x00253634 File Offset: 0x00251834
	public int Joining
	{
		get
		{
			return this.joining.Count;
		}
	}

	// Token: 0x17000808 RID: 2056
	// (get) Token: 0x060066EF RID: 26351 RVA: 0x00253644 File Offset: 0x00251844
	public bool IsServerFull
	{
		get
		{
			return SingletonComponent<global::ServerMgr>.Instance.AvailableSlots - this.Joining <= 0;
		}
	}

	// Token: 0x060066F0 RID: 26352 RVA: 0x00253660 File Offset: 0x00251860
	public void SkipQueue(ulong userid)
	{
		for (int i = 0; i < this.queue.Count; i++)
		{
			Connection connection = this.queue[i];
			if (connection.userid == userid)
			{
				this.JoinGame(connection);
				return;
			}
		}
	}

	// Token: 0x060066F1 RID: 26353 RVA: 0x002536A4 File Offset: 0x002518A4
	internal void Join(Connection connection)
	{
		if (Interface.CallHook("OnConnectionQueue", connection) != null)
		{
			return;
		}
		this.nextMessageTime = 0f;
		if ((this.Queued == 0 && !this.IsServerFull) || this.CanJumpQueue(connection))
		{
			this.JoinGame(connection);
			return;
		}
		connection.state = Connection.State.InQueue;
		this.queue.Add(connection);
	}

	// Token: 0x060066F2 RID: 26354 RVA: 0x00253700 File Offset: 0x00251900
	public void Cycle(int availableSlots)
	{
		if (Interface.CallHook("OnQueueCycle", availableSlots) != null)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup > this.nextCleanupReservedSlots)
		{
			this.nextCleanupReservedSlots = UnityEngine.Time.realtimeSinceStartup + 1f;
			this.CleanupExpiredReservedSlots();
		}
		if (this.queue.Count == 0)
		{
			return;
		}
		this.SendQueueUpdates();
		if (!this.IsServerFull)
		{
			this.JoinGame(this.queue[0]);
		}
	}

	// Token: 0x060066F3 RID: 26355 RVA: 0x00253774 File Offset: 0x00251974
	public void SendQueueUpdates()
	{
		if (this.nextMessageTime > UnityEngine.Time.realtimeSinceStartup)
		{
			return;
		}
		this.nextMessageTime = UnityEngine.Time.realtimeSinceStartup + 10f;
		for (int i = 0; i < this.queue.Count; i++)
		{
			this.SendQueueUpdate(this.queue[i], i);
		}
	}

	// Token: 0x060066F4 RID: 26356 RVA: 0x002537CC File Offset: 0x002519CC
	public void SendQueueUpdate(Connection c, int position)
	{
		if (Interface.CallHook("OnQueueUpdate", c, position) != null)
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.QueueUpdate);
		netWrite.UInt16((ushort)this.Queued);
		netWrite.UInt16((ushort)position);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			PacketProfiler.LogDetailedOutbound(Message.Type.QueueUpdate, NetworkableId.EmptyId, null, (int)netWrite.Length, null, Epoch.Current, true, "");
		}
		netWrite.Send(new SendInfo(c));
	}

	// Token: 0x060066F5 RID: 26357 RVA: 0x0025384C File Offset: 0x00251A4C
	public void RemoveConnection(Connection connection)
	{
		if (Interface.CallHook("OnConnectionDequeue", connection) != null)
		{
			return;
		}
		if (this.queue.Remove(connection))
		{
			this.nextMessageTime = 0f;
		}
		this.joining.Remove(connection);
	}

	// Token: 0x060066F6 RID: 26358 RVA: 0x00253884 File Offset: 0x00251A84
	public void TryAddReservedSlot(Connection connection)
	{
		if (connection.canReserveSlot && (connection.state == Connection.State.Connected || connection.state == Connection.State.Welcoming))
		{
			this.AddReservation(connection.userid);
		}
	}

	// Token: 0x060066F7 RID: 26359 RVA: 0x002538AC File Offset: 0x00251AAC
	private void JoinGame(Connection connection)
	{
		this.queue.Remove(connection);
		connection.state = Connection.State.Welcoming;
		this.RemoveReservedSlot(connection.userid);
		this.nextMessageTime = 0f;
		this.joining.Add(connection);
		SingletonComponent<global::ServerMgr>.Instance.JoinGame(connection);
	}

	// Token: 0x060066F8 RID: 26360 RVA: 0x002538FC File Offset: 0x00251AFC
	public void JoinedGame(Connection connection)
	{
		this.RemoveConnection(connection);
	}

	// Token: 0x060066F9 RID: 26361 RVA: 0x00253908 File Offset: 0x00251B08
	private void AddReservation(ulong userId)
	{
		global::ConnectionQueue.ReservedServerSlot reservedServerSlot = this.FindQueueSpot(userId);
		if (reservedServerSlot == null)
		{
			reservedServerSlot = Facepunch.Pool.Get<global::ConnectionQueue.ReservedServerSlot>();
			this.reservedSlots.Add(reservedServerSlot);
		}
		reservedServerSlot.UserId = userId;
		reservedServerSlot.Expiry = UnityEngine.Time.realtimeSinceStartup + (float)ConVar.Server.rejoin_delay;
	}

	// Token: 0x060066FA RID: 26362 RVA: 0x0025394C File Offset: 0x00251B4C
	private void CleanupExpiredReservedSlots()
	{
		if (this.reservedSlots.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
		for (int i = 0; i < this.reservedSlots.Count; i++)
		{
			global::ConnectionQueue.ReservedServerSlot reservedServerSlot = this.reservedSlots[i];
			if (realtimeSinceStartup > reservedServerSlot.Expiry)
			{
				this.reservedSlots.RemoveAt(i);
				i--;
				Facepunch.Pool.Free<global::ConnectionQueue.ReservedServerSlot>(ref reservedServerSlot);
			}
		}
	}

	// Token: 0x060066FB RID: 26363 RVA: 0x002539B0 File Offset: 0x00251BB0
	private global::ConnectionQueue.ReservedServerSlot FindQueueSpot(ulong userId)
	{
		foreach (global::ConnectionQueue.ReservedServerSlot reservedServerSlot in this.reservedSlots)
		{
			if (reservedServerSlot.UserId == userId)
			{
				return reservedServerSlot;
			}
		}
		return null;
	}

	// Token: 0x060066FC RID: 26364 RVA: 0x00253A0C File Offset: 0x00251C0C
	private void RemoveReservedSlot(ulong userId)
	{
		for (int i = 0; i < this.reservedSlots.Count; i++)
		{
			global::ConnectionQueue.ReservedServerSlot reservedServerSlot = this.reservedSlots[i];
			if (reservedServerSlot.UserId == userId)
			{
				this.reservedSlots.RemoveAt(i);
				i--;
				Facepunch.Pool.Free<global::ConnectionQueue.ReservedServerSlot>(ref reservedServerSlot);
			}
		}
	}

	// Token: 0x060066FD RID: 26365 RVA: 0x00253A5C File Offset: 0x00251C5C
	private bool CanJumpQueue(Connection connection)
	{
		object obj = Interface.CallHook("CanBypassQueue", connection);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (global::DeveloperList.Contains(connection.userid))
		{
			return true;
		}
		global::ServerUsers.User user = global::ServerUsers.Get(connection.userid);
		if (user != null && user.group == global::ServerUsers.UserGroup.Moderator)
		{
			return true;
		}
		if (user != null && user.group == global::ServerUsers.UserGroup.Owner)
		{
			return true;
		}
		if (user != null && user.group == global::ServerUsers.UserGroup.SkipQueue)
		{
			return true;
		}
		for (int i = 0; i < this.reservedSlots.Count; i++)
		{
			if (this.reservedSlots[i].UserId == connection.userid && this.reservedSlots[i].Expiry > UnityEngine.Time.realtimeSinceStartup)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060066FE RID: 26366 RVA: 0x00253B14 File Offset: 0x00251D14
	public bool IsQueued(ulong userid)
	{
		for (int i = 0; i < this.queue.Count; i++)
		{
			if (this.queue[i].userid == userid)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060066FF RID: 26367 RVA: 0x00253B50 File Offset: 0x00251D50
	public bool IsJoining(ulong userid)
	{
		for (int i = 0; i < this.joining.Count; i++)
		{
			if (this.joining[i].userid == userid)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0400571E RID: 22302
	public List<Connection> queue = new List<Connection>();

	// Token: 0x0400571F RID: 22303
	public List<Connection> joining = new List<Connection>();

	// Token: 0x04005720 RID: 22304
	private List<global::ConnectionQueue.ReservedServerSlot> reservedSlots = new List<global::ConnectionQueue.ReservedServerSlot>();

	// Token: 0x04005721 RID: 22305
	private float nextCleanupReservedSlots;

	// Token: 0x04005722 RID: 22306
	public float nextMessageTime;

	// Token: 0x02000F4B RID: 3915
	private class ReservedServerSlot : Facepunch.Pool.IPooled
	{
		// Token: 0x06006701 RID: 26369 RVA: 0x00253BB8 File Offset: 0x00251DB8
		public void EnterPool()
		{
		}

		// Token: 0x06006702 RID: 26370 RVA: 0x00253BBC File Offset: 0x00251DBC
		public void LeavePool()
		{
			this.UserId = 0UL;
			this.Expiry = 0f;
		}

		// Token: 0x04005723 RID: 22307
		public ulong UserId;

		// Token: 0x04005724 RID: 22308
		public float Expiry;
	}
}
