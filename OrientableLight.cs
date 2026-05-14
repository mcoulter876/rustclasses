using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200025B RID: 603
public class OrientableLight : global::SimpleLight
{
	// Token: 0x0600276C RID: 10092 RVA: 0x000F9520 File Offset: 0x000F7720
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("OrientableLight.OnRpcMessage", 0))
		{
			if (rpc == 3353964129U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_SetDir ");
				}
				using (TimeWarning.New("SERVER_SetDir", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3353964129U, "SERVER_SetDir", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3353964129U, "SERVER_SetDir", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_SetDir(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_SetDir", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x0600276D RID: 10093 RVA: 0x000F96F0 File Offset: 0x000F78F0
	private bool IsFacingDown
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved18);
		}
	}

	// Token: 0x0600276E RID: 10094 RVA: 0x000F9700 File Offset: 0x000F7900
	public override int ConsumptionAmount()
	{
		return 5;
	}

	// Token: 0x0600276F RID: 10095 RVA: 0x000F9704 File Offset: 0x000F7904
	public void UpdateRotation(float delta)
	{
		if (base.isServer)
		{
			Quaternion to = Quaternion.Euler(this.pitchAmount, 0f, 0f);
			Quaternion to2 = Quaternion.Euler(0f, this.yawAmount, 0f);
			this.pitch.transform.localRotation = Mathx.Lerp(this.pitch.transform.localRotation, to, this.serverLerpSpeed, delta);
			this.yaw.transform.localRotation = Mathx.Lerp(this.yaw.transform.localRotation, to2, this.serverLerpSpeed, delta);
			return;
		}
	}

	// Token: 0x06002770 RID: 10096 RVA: 0x000F97A4 File Offset: 0x000F79A4
	private void ResetRotation()
	{
		this.lastPitchAmount = 0f;
		this.lastYawAmount = 0f;
		this.yaw.transform.localRotation = Quaternion.identity;
		this.pitch.transform.localRotation = Quaternion.identity;
		this.SetPivot();
	}

	// Token: 0x06002771 RID: 10097 RVA: 0x000F97F8 File Offset: 0x000F79F8
	private void SetPivot()
	{
		if (!this.pivotAutoAdjust)
		{
			return;
		}
		if (this.IsFacingDown)
		{
			this.pivotOrigin.localRotation = Quaternion.Euler(90f, 0f, 180f);
			return;
		}
		this.pivotOrigin.localRotation = Quaternion.identity;
	}

	// Token: 0x06002772 RID: 10098 RVA: 0x000F9848 File Offset: 0x000F7A48
	public override void ServerInit()
	{
		base.ServerInit();
		bool b = Mathf.Abs(Vector3.Dot(base.transform.forward, Vector3.up)) > 0.9f;
		base.SetFlag(global::BaseEntity.Flags.Reserved18, b, false, true);
		this.SetPivot();
	}

	// Token: 0x06002773 RID: 10099 RVA: 0x000F9894 File Offset: 0x000F7A94
	public void ServerTick()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		this.UpdateRotation(UnityEngine.Time.deltaTime);
	}

	// Token: 0x06002774 RID: 10100 RVA: 0x000F98AC File Offset: 0x000F7AAC
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.ResetRotation();
		base.ClientRPC(global::RpcTarget.Player("CLIENT_OnDeployed", deployedBy));
	}

	// Token: 0x06002775 RID: 10101 RVA: 0x000F98D0 File Offset: 0x000F7AD0
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_SetDir(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player.CanBuild())
		{
			return;
		}
		Vector3 a = Vector3Ex.Direction(player.eyes.position, this.yaw.transform.position);
		Vector3 normalized = player.eyes.HeadRay().direction.normalized;
		Vector3 normalized2 = Vector3.Lerp(a, normalized, 0.3f).normalized;
		Vector3 vector = global::BaseMountable.ConvertVector(Quaternion.LookRotation(Quaternion.Inverse(this.pivotOrigin.rotation) * normalized2).eulerAngles);
		float num = vector.x;
		float num2 = vector.y;
		if (!this.IsFacingDown)
		{
			num = Mathf.Clamp(num, this.pitchClamp.x, this.pitchClamp.y);
			num2 = Mathf.Clamp(num2, this.yawClamp.x, this.yawClamp.y);
		}
		this.pitchAmount += Mathf.DeltaAngle(this.pitchAmount, num);
		this.yawAmount += Mathf.DeltaAngle(this.yawAmount, num2);
		if (this.reorientEffect.isValid)
		{
			global::Effect.server.Run(this.reorientEffect.resourcePath, base.transform.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002776 RID: 10102 RVA: 0x000F9A34 File Offset: 0x000F7C34
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.rcEntity == null)
		{
			info.msg.rcEntity = Facepunch.Pool.Get<RCEntity>();
		}
		info.msg.rcEntity.aim.x = this.pitchAmount;
		info.msg.rcEntity.aim.y = this.yawAmount;
		info.msg.rcEntity.aim.z = 0f;
		if (base.isServer)
		{
			if (this.lastPitchAmount != this.pitchAmount || this.lastYawAmount != this.yawAmount)
			{
				base.InvokeRepeating(new Action(this.ServerTick), 0f, 0f);
				base.Invoke(delegate()
				{
					base.CancelInvoke(new Action(this.ServerTick));
				}, 5f);
			}
			this.lastPitchAmount = this.pitchAmount;
			this.lastYawAmount = this.yawAmount;
		}
	}

	// Token: 0x06002777 RID: 10103 RVA: 0x000F9B24 File Offset: 0x000F7D24
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.rcEntity != null && base.isServer)
		{
			this.pitchAmount = info.msg.rcEntity.aim.x;
			this.yawAmount = info.msg.rcEntity.aim.y;
		}
	}

	// Token: 0x04001574 RID: 5492
	public Transform pivotOrigin;

	// Token: 0x04001575 RID: 5493
	public Transform yaw;

	// Token: 0x04001576 RID: 5494
	public Transform pitch;

	// Token: 0x04001577 RID: 5495
	public bool pivotAutoAdjust = true;

	// Token: 0x04001578 RID: 5496
	[Space]
	public Vector2 pitchClamp = new Vector2(-50f, 50f);

	// Token: 0x04001579 RID: 5497
	public Vector2 yawClamp = new Vector2(-50f, 50f);

	// Token: 0x0400157A RID: 5498
	[Space]
	public float serverLerpSpeed = 15f;

	// Token: 0x0400157B RID: 5499
	public float clientLerpSpeed = 10f;

	// Token: 0x0400157C RID: 5500
	[Space]
	public global::GameObjectRef reorientEffect;

	// Token: 0x0400157D RID: 5501
	public const global::BaseEntity.Flags Flag_FacingDown = global::BaseEntity.Flags.Reserved18;

	// Token: 0x0400157E RID: 5502
	private float pitchAmount;

	// Token: 0x0400157F RID: 5503
	private float yawAmount;

	// Token: 0x04001580 RID: 5504
	private float lastPitchAmount;

	// Token: 0x04001581 RID: 5505
	private float lastYawAmount;

	// Token: 0x04001582 RID: 5506
	public static Translate.Phrase TipPhrase = new Translate.Phrase("gametip_spotlight", "Use a hammer to adjust the spotlight direction");
}
