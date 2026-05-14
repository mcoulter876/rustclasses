using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000055 RID: 85
public class PatternFirework : global::MortarFirework, global::IUGCBrowserEntity
{
	// Token: 0x06000168 RID: 360 RVA: 0x000084DC File Offset: 0x000066DC
	public override void DestroyShared()
	{
		base.DestroyShared();
		ProtoBuf.PatternFirework.Design design = this.Design;
		if (design != null)
		{
			design.Dispose();
		}
		this.Design = null;
	}

	// Token: 0x06000169 RID: 361 RVA: 0x000084FC File Offset: 0x000066FC
	public override void ServerInit()
	{
		base.ServerInit();
		this.ShellFuseLength = global::PatternFirework.FuseLength.Medium;
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000850C File Offset: 0x0000670C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	private void StartOpenDesigner(global::BaseEntity.RPCMessage rpc)
	{
		if (!this.PlayerCanModify(rpc.player))
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("OpenDesigner", rpc.player));
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00008534 File Offset: 0x00006734
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(ProtoBuf.PatternFirework.Design)
	})]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void ServerSetFireworkDesign(global::BaseEntity.RPCMessage rpc)
	{
		if (!this.PlayerCanModify(rpc.player))
		{
			return;
		}
		ProtoBuf.PatternFirework.Design design = rpc.read.Proto<ProtoBuf.PatternFirework.Design>(null);
		if (Interface.CallHook("OnFireworkDesignChange", this, design, rpc.player) != null)
		{
			return;
		}
		if (((design != null) ? design.stars : null) != null)
		{
			while (design.stars.Count > this.MaxStars)
			{
				int index = design.stars.Count - 1;
				design.stars[index].Dispose();
				design.stars.RemoveAt(index);
			}
			foreach (ProtoBuf.PatternFirework.Star star in design.stars)
			{
				star.position = new Vector2(Mathf.Clamp(star.position.x, -1f, 1f), Mathf.Clamp(star.position.y, -1f, 1f));
				star.color = new Color(Mathf.Clamp01(star.color.r), Mathf.Clamp01(star.color.g), Mathf.Clamp01(star.color.b), 1f);
			}
			design.editedBy = rpc.player.userID;
		}
		ProtoBuf.PatternFirework.Design design2 = this.Design;
		if (design2 != null)
		{
			design2.Dispose();
		}
		this.Design = design;
		Interface.CallHook("OnFireworkDesignChanged", this, design, rpc.player);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x0600016C RID: 364 RVA: 0x000086D0 File Offset: 0x000068D0
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void SetShellFuseLength(global::BaseEntity.RPCMessage rpc)
	{
		if (!this.PlayerCanModify(rpc.player))
		{
			return;
		}
		this.ShellFuseLength = (global::PatternFirework.FuseLength)Mathf.Clamp(rpc.read.Int32(), 0, 2);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00008700 File Offset: 0x00006900
	private bool PlayerCanModify(global::BasePlayer player)
	{
		if (player == null || !player.CanInteract())
		{
			return false;
		}
		object obj = Interface.CallHook("CanDesignFirework", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege();
		return !(buildingPrivilege != null) || buildingPrivilege.CanAdministrate(player);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0000875C File Offset: 0x0000695C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.patternFirework = Facepunch.Pool.Get<ProtoBuf.PatternFirework>();
		ProtoBuf.PatternFirework patternFirework = info.msg.patternFirework;
		ProtoBuf.PatternFirework.Design design = this.Design;
		patternFirework.design = ((design != null) ? design.Copy() : null);
		info.msg.patternFirework.shellFuseLength = (int)this.ShellFuseLength;
	}

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x0600016F RID: 367 RVA: 0x000087B8 File Offset: 0x000069B8
	public uint[] GetContentCRCs
	{
		get
		{
			if (this.Design == null || this.Design.stars.Count <= 0)
			{
				return Array.Empty<uint>();
			}
			return new uint[]
			{
				1U
			};
		}
	}

	// Token: 0x06000170 RID: 368 RVA: 0x000087E8 File Offset: 0x000069E8
	public void ClearContent()
	{
		ProtoBuf.PatternFirework.Design design = this.Design;
		if (design != null)
		{
			design.Dispose();
		}
		this.Design = null;
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x06000171 RID: 369 RVA: 0x00008808 File Offset: 0x00006A08
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.PatternBoomer;
		}
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x06000172 RID: 370 RVA: 0x0000880C File Offset: 0x00006A0C
	public List<ulong> EditingHistory
	{
		get
		{
			if (this.Design == null)
			{
				return new List<ulong>();
			}
			return new List<ulong>
			{
				this.Design.editedBy
			};
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x06000173 RID: 371 RVA: 0x00008834 File Offset: 0x00006A34
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x06000174 RID: 372 RVA: 0x00008838 File Offset: 0x00006A38
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00008840 File Offset: 0x00006A40
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.patternFirework != null)
		{
			ProtoBuf.PatternFirework.Design design = this.Design;
			if (design != null)
			{
				design.Dispose();
			}
			ProtoBuf.PatternFirework.Design design2 = info.msg.patternFirework.design;
			this.Design = ((design2 != null) ? design2.Copy() : null);
			this.ShellFuseLength = (global::PatternFirework.FuseLength)info.msg.patternFirework.shellFuseLength;
		}
	}

	// Token: 0x06000176 RID: 374 RVA: 0x000088AC File Offset: 0x00006AAC
	public float GetShellFuseLength()
	{
		switch (this.ShellFuseLength)
		{
		case global::PatternFirework.FuseLength.Short:
			return this.ShellFuseLengthShort;
		case global::PatternFirework.FuseLength.Medium:
			return this.ShellFuseLengthMed;
		case global::PatternFirework.FuseLength.Long:
			return this.ShellFuseLengthLong;
		default:
			return this.ShellFuseLengthMed;
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x000088F0 File Offset: 0x00006AF0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PatternFirework.OnRpcMessage", 0))
		{
			if (rpc == 3850129568U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerSetFireworkDesign ");
				}
				using (TimeWarning.New("ServerSetFireworkDesign", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3850129568U, "ServerSetFireworkDesign", this, player, 5UL))
						{
							return true;
						}
						long position = msg.read.Position;
						using (ProtoBuf.PatternFirework.Design design = msg.read.Proto<ProtoBuf.PatternFirework.Design>(null))
						{
							using (List<ProtoBuf.PatternFirework.Star>.Enumerator enumerator = design.stars.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									if (!global::BaseEntity.RPC_Server.InputValidation.Test(enumerator.Current.position))
									{
										return true;
									}
								}
							}
							msg.read.Position = position;
							if (!global::BaseEntity.RPC_Server.IsVisible.Test(3850129568U, "ServerSetFireworkDesign", this, player, 3f))
							{
								return true;
							}
						}
					}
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
							this.ServerSetFireworkDesign(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerSetFireworkDesign", true);
					}
				}
				return true;
			}
			if (rpc == 2132764204U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetShellFuseLength ");
				}
				using (TimeWarning.New("SetShellFuseLength", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2132764204U, "SetShellFuseLength", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2132764204U, "SetShellFuseLength", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage shellFuseLength = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetShellFuseLength(shellFuseLength);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SetShellFuseLength", true);
					}
				}
				return true;
			}
			if (rpc == 2760408151U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StartOpenDesigner ");
				}
				using (TimeWarning.New("StartOpenDesigner", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2760408151U, "StartOpenDesigner", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2760408151U, "StartOpenDesigner", this, player, 3f))
						{
							return true;
						}
					}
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
							this.StartOpenDesigner(rpc3);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in StartOpenDesigner", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x04000167 RID: 359
	public const int CurrentVersion = 1;

	// Token: 0x04000168 RID: 360
	[Header("PatternFirework")]
	public global::GameObjectRef FireworkDesignerDialog;

	// Token: 0x04000169 RID: 361
	public int MaxStars = 25;

	// Token: 0x0400016A RID: 362
	public float ShellFuseLengthShort = 3f;

	// Token: 0x0400016B RID: 363
	public float ShellFuseLengthMed = 5.5f;

	// Token: 0x0400016C RID: 364
	public float ShellFuseLengthLong = 8f;

	// Token: 0x0400016D RID: 365
	[NonSerialized]
	public ProtoBuf.PatternFirework.Design Design;

	// Token: 0x0400016E RID: 366
	[NonSerialized]
	public global::PatternFirework.FuseLength ShellFuseLength;

	// Token: 0x02000056 RID: 86
	public enum FuseLength
	{
		// Token: 0x04000170 RID: 368
		Short,
		// Token: 0x04000171 RID: 369
		Medium,
		// Token: 0x04000172 RID: 370
		Long,
		// Token: 0x04000173 RID: 371
		Max = 2
	}
}
