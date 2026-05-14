using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000315 RID: 789
public class WheelSwitch : global::IOEntity
{
	// Token: 0x06003290 RID: 12944 RVA: 0x00144FF0 File Offset: 0x001431F0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WheelSwitch.OnRpcMessage", 0))
		{
			if (rpc == 2223603322U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - BeginRotate ");
				}
				using (TimeWarning.New("BeginRotate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2223603322U, "BeginRotate", this, player, 3f))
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
							this.BeginRotate(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in BeginRotate", true);
					}
				}
				return true;
			}
			if (rpc == 434251040U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - CancelRotate ");
				}
				using (TimeWarning.New("CancelRotate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(434251040U, "CancelRotate", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.CancelRotate(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in CancelRotate", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003291 RID: 12945 RVA: 0x0014530C File Offset: 0x0014350C
	public override void ResetIOState()
	{
		this.CancelPlayerRotation();
	}

	// Token: 0x06003292 RID: 12946 RVA: 0x00145314 File Offset: 0x00143514
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void BeginRotate(global::BaseEntity.RPCMessage msg)
	{
		if (this.IsBeingRotated())
		{
			return;
		}
		base.SetFlag(this.BeingRotated, true, false, true);
		this.rotatorPlayer = msg.player;
		base.InvokeRepeating(new Action(this.RotateProgress), 0f, this.progressTickRate);
	}

	// Token: 0x06003293 RID: 12947 RVA: 0x00145364 File Offset: 0x00143564
	public void CancelPlayerRotation()
	{
		base.CancelInvoke(new Action(this.RotateProgress));
		base.SetFlag(this.BeingRotated, false, false, true);
		foreach (global::IOEntity.IOSlot ioslot in this.outputs)
		{
			if (ioslot.connectedTo.Get(true) != null)
			{
				ioslot.connectedTo.Get(true).IOInput(this, this.ioType, 0f, ioslot.connectedToSlot);
			}
		}
		this.rotatorPlayer = null;
	}

	// Token: 0x06003294 RID: 12948 RVA: 0x001453EC File Offset: 0x001435EC
	public void RotateProgress()
	{
		if (!this.rotatorPlayer || this.rotatorPlayer.IsDead() || this.rotatorPlayer.IsSleeping() || Vector3Ex.Distance2D(this.rotatorPlayer.transform.position, base.transform.position) > 2f)
		{
			this.CancelPlayerRotation();
			return;
		}
		float num = this.kineticEnergyPerSec * this.progressTickRate;
		foreach (global::IOEntity.IOSlot ioslot in this.outputs)
		{
			if (ioslot.connectedTo.Get(true) != null)
			{
				num = ioslot.connectedTo.Get(true).IOInput(this, this.ioType, num, ioslot.connectedToSlot);
			}
		}
		if (num == 0f)
		{
			this.SetRotateProgress(this.rotateProgress + 0.1f);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003295 RID: 12949 RVA: 0x001454CC File Offset: 0x001436CC
	public void SetRotateProgress(float newValue)
	{
		float num = this.rotateProgress;
		this.rotateProgress = newValue;
		base.SetFlag(global::BaseEntity.Flags.Reserved4, num != newValue, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.CancelInvoke(new Action(this.StoppedRotatingCheck));
		base.Invoke(new Action(this.StoppedRotatingCheck), 0.25f);
	}

	// Token: 0x06003296 RID: 12950 RVA: 0x0014552C File Offset: 0x0014372C
	public void StoppedRotatingCheck()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, true);
	}

	// Token: 0x06003297 RID: 12951 RVA: 0x0014553C File Offset: 0x0014373C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void CancelRotate(global::BaseEntity.RPCMessage msg)
	{
		this.CancelPlayerRotation();
	}

	// Token: 0x06003298 RID: 12952 RVA: 0x00145544 File Offset: 0x00143744
	public void Powered()
	{
		float inputAmount = this.kineticEnergyPerSec * this.progressTickRate;
		foreach (global::IOEntity.IOSlot ioslot in this.outputs)
		{
			if (ioslot.connectedTo.Get(true) != null)
			{
				inputAmount = ioslot.connectedTo.Get(true).IOInput(this, this.ioType, inputAmount, ioslot.connectedToSlot);
			}
		}
		this.SetRotateProgress(this.rotateProgress + 0.1f);
	}

	// Token: 0x06003299 RID: 12953 RVA: 0x001455C0 File Offset: 0x001437C0
	public override float IOInput(global::IOEntity from, global::IOEntity.IOType inputType, float inputAmount, int slot = 0)
	{
		if (inputAmount < 0f)
		{
			this.SetRotateProgress(this.rotateProgress + inputAmount);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		if (inputType == global::IOEntity.IOType.Electric && slot == 1)
		{
			if (inputAmount == 0f)
			{
				base.CancelInvoke(new Action(this.Powered));
			}
			else
			{
				base.InvokeRepeating(new Action(this.Powered), 0f, this.progressTickRate);
			}
		}
		return Mathf.Clamp(inputAmount - 1f, 0f, inputAmount);
	}

	// Token: 0x0600329A RID: 12954 RVA: 0x00145640 File Offset: 0x00143840
	public bool IsBeingRotated()
	{
		return base.HasFlag(this.BeingRotated);
	}

	// Token: 0x0600329B RID: 12955 RVA: 0x00145650 File Offset: 0x00143850
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.sphereEntity == null)
		{
			return;
		}
		this.rotateProgress = info.msg.sphereEntity.radius;
	}

	// Token: 0x0600329C RID: 12956 RVA: 0x00145680 File Offset: 0x00143880
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.sphereEntity = Facepunch.Pool.Get<ProtoBuf.SphereEntity>();
		info.msg.sphereEntity.radius = this.rotateProgress;
	}

	// Token: 0x04001D99 RID: 7577
	public Transform wheelObj;

	// Token: 0x04001D9A RID: 7578
	public float rotateSpeed = 90f;

	// Token: 0x04001D9B RID: 7579
	public global::BaseEntity.Flags BeingRotated = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001D9C RID: 7580
	public global::BaseEntity.Flags RotatingLeft = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001D9D RID: 7581
	public global::BaseEntity.Flags RotatingRight = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001D9E RID: 7582
	public float rotateProgress;

	// Token: 0x04001D9F RID: 7583
	public Animator animator;

	// Token: 0x04001DA0 RID: 7584
	public float kineticEnergyPerSec = 1f;

	// Token: 0x04001DA1 RID: 7585
	private global::BasePlayer rotatorPlayer;

	// Token: 0x04001DA2 RID: 7586
	private float progressTickRate = 0.1f;
}
