using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002CD RID: 717
[ConsoleSystem.Factory("stash")]
public class StashContainer : global::StorageContainer
{
	// Token: 0x06002E73 RID: 11891 RVA: 0x00127F50 File Offset: 0x00126150
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("StashContainer.OnRpcMessage", 0))
		{
			if (rpc == 4130263076U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_HideStash ");
				}
				using (TimeWarning.New("RPC_HideStash", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4130263076U, "RPC_HideStash", this, player, 3f))
						{
							return true;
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
							this.RPC_HideStash(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_HideStash", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002E74 RID: 11892 RVA: 0x00128104 File Offset: 0x00126304
	public bool PlayerInRange(global::BasePlayer ply)
	{
		if (Vector3.Distance(base.transform.position, ply.transform.position) <= this.uncoverRange)
		{
			Vector3 normalized = (base.transform.position - ply.eyes.position).normalized;
			if (Vector3.Dot(ply.eyes.BodyForward(), normalized) > 0.95f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002E75 RID: 11893 RVA: 0x00128174 File Offset: 0x00126374
	public override void InitShared()
	{
		base.InitShared();
		this.visuals.transform.localPosition = this.visuals.transform.localPosition.WithY(this.raisedOffset);
	}

	// Token: 0x06002E76 RID: 11894 RVA: 0x001281A8 File Offset: 0x001263A8
	public void DoOccludedCheck()
	{
		if (UnityEngine.Physics.SphereCast(new Ray(base.transform.position + Vector3.up * 5f, Vector3.down), 0.25f, 5f, 2097152))
		{
			if (Interface.CallHook("OnStashOcclude", this) != null)
			{
				return;
			}
			this.DropItems(null);
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06002E77 RID: 11895 RVA: 0x00128214 File Offset: 0x00126414
	public void OnPhysicsNeighbourChanged()
	{
		if (!base.IsInvoking(new Action(this.DoOccludedCheck)))
		{
			base.Invoke(new Action(this.DoOccludedCheck), UnityEngine.Random.Range(5f, 10f));
		}
	}

	// Token: 0x06002E78 RID: 11896 RVA: 0x0012824C File Offset: 0x0012644C
	private void RemoveFromNetworkRange()
	{
		base.limitNetworking = true;
	}

	// Token: 0x06002E79 RID: 11897 RVA: 0x00128258 File Offset: 0x00126458
	private void ReturnToNetworkRange()
	{
		if (base.limitNetworking)
		{
			base.limitNetworking = false;
			base.SendNetworkUpdateImmediate();
		}
		base.CancelInvoke(new Action(this.RemoveFromNetworkRange));
	}

	// Token: 0x06002E7A RID: 11898 RVA: 0x00128284 File Offset: 0x00126484
	public void SetHidden(bool isHidden)
	{
		if (UnityEngine.Time.realtimeSinceStartup - this.lastToggleTime < 3f)
		{
			return;
		}
		if (isHidden == base.HasFlag(global::BaseEntity.Flags.Reserved5))
		{
			return;
		}
		if (isHidden)
		{
			base.Invoke(new Action(this.RemoveFromNetworkRange), 3f);
		}
		else
		{
			this.ReturnToNetworkRange();
		}
		this.lastToggleTime = UnityEngine.Time.realtimeSinceStartup;
		base.Invoke(new Action(this.Decay), 259200f);
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, isHidden, false, true);
		}
	}

	// Token: 0x06002E7B RID: 11899 RVA: 0x00128310 File Offset: 0x00126510
	public void DisableNetworking()
	{
		base.limitNetworking = true;
		base.SetFlag(global::BaseEntity.Flags.Disabled, true, false, true);
	}

	// Token: 0x06002E7C RID: 11900 RVA: 0x00128324 File Offset: 0x00126524
	public void Decay()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06002E7D RID: 11901 RVA: 0x00128330 File Offset: 0x00126530
	public override void ServerInit()
	{
		base.ServerInit();
		this.SetHidden(false);
	}

	// Token: 0x06002E7E RID: 11902 RVA: 0x00128340 File Offset: 0x00126540
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.IsHidden())
		{
			this.RemoveFromNetworkRange();
		}
	}

	// Token: 0x06002E7F RID: 11903 RVA: 0x00128358 File Offset: 0x00126558
	public void ToggleHidden()
	{
		this.SetHidden(!this.IsHidden());
	}

	// Token: 0x06002E80 RID: 11904 RVA: 0x0012836C File Offset: 0x0012656C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_HideStash(global::BaseEntity.RPCMessage rpc)
	{
		if (Interface.CallHook("CanHideStash", rpc.player, this) != null)
		{
			return;
		}
		Facepunch.Rust.Analytics.Azure.OnStashHidden(rpc.player, this);
		this.SetHidden(true);
		Interface.CallHook("OnStashHidden", this, rpc.player);
	}

	// Token: 0x06002E81 RID: 11905 RVA: 0x001283A8 File Offset: 0x001265A8
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		bool flag = (old & global::BaseEntity.Flags.Reserved5) == global::BaseEntity.Flags.Reserved5;
		bool flag2 = (next & global::BaseEntity.Flags.Reserved5) == global::BaseEntity.Flags.Reserved5;
		if (flag != flag2)
		{
			float to = flag2 ? this.burriedOffset : this.raisedOffset;
			LeanTween.cancel(this.visuals.gameObject);
			LeanTween.moveLocalY(this.visuals.gameObject, to, 1f);
		}
	}

	// Token: 0x06002E82 RID: 11906 RVA: 0x00128418 File Offset: 0x00126618
	public bool IsHidden()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved5);
	}

	// Token: 0x04001A36 RID: 6710
	public Transform visuals;

	// Token: 0x04001A37 RID: 6711
	public float burriedOffset;

	// Token: 0x04001A38 RID: 6712
	public float raisedOffset;

	// Token: 0x04001A39 RID: 6713
	public global::GameObjectRef buryEffect;

	// Token: 0x04001A3A RID: 6714
	public float uncoverRange = 3f;

	// Token: 0x04001A3B RID: 6715
	public float uncoverTime = 2f;

	// Token: 0x04001A3C RID: 6716
	[ServerVar(Name = "reveal_tick_rate")]
	public static float PlayerDetectionTickRate = 0.5f;

	// Token: 0x04001A3D RID: 6717
	private float lastToggleTime;

	// Token: 0x020002CE RID: 718
	public static class StashContainerFlags
	{
		// Token: 0x04001A3E RID: 6718
		public const global::BaseEntity.Flags Hidden = global::BaseEntity.Flags.Reserved5;
	}
}
