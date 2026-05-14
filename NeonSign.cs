using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000253 RID: 595
public class NeonSign : global::Signage
{
	// Token: 0x06002722 RID: 10018 RVA: 0x000F6DB0 File Offset: 0x000F4FB0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("NeonSign.OnRpcMessage", 0))
		{
			if (rpc == 2433901419U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetAnimationSpeed ");
				}
				using (TimeWarning.New("SetAnimationSpeed", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2433901419U, "SetAnimationSpeed", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2433901419U, "SetAnimationSpeed", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpcmessage = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetAnimationSpeed(rpcmessage);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetAnimationSpeed", true);
					}
				}
				return true;
			}
			if (rpc == 1919786296U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UpdateNeonColors ");
				}
				using (TimeWarning.New("UpdateNeonColors", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1919786296U, "UpdateNeonColors", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1919786296U, "UpdateNeonColors", this, player, 3f, false))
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
							this.UpdateNeonColors(msg2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in UpdateNeonColors", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002723 RID: 10019 RVA: 0x000F7104 File Offset: 0x000F5304
	public override int ConsumptionAmount()
	{
		return this.powerConsumption;
	}

	// Token: 0x06002724 RID: 10020 RVA: 0x000F710C File Offset: 0x000F530C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.neonSign != null)
		{
			if (this.frameLighting != null)
			{
				foreach (ProtoBuf.NeonSign.Lights lights in this.frameLighting)
				{
					Facepunch.Pool.Free<ProtoBuf.NeonSign.Lights>(ref lights);
				}
				Facepunch.Pool.Free<ProtoBuf.NeonSign.Lights>(ref this.frameLighting, false);
			}
			this.frameLighting = info.msg.neonSign.frameLighting;
			info.msg.neonSign.frameLighting = null;
			this.currentFrame = Mathf.Clamp(info.msg.neonSign.currentFrame, 0, this.paintableSources.Length);
			this.animationSpeed = Mathf.Clamp(info.msg.neonSign.animationSpeed, 0.5f, 5f);
		}
	}

	// Token: 0x06002725 RID: 10021 RVA: 0x000F71FC File Offset: 0x000F53FC
	public override void ServerInit()
	{
		base.ServerInit();
		this.animationLoopAction = new Action(this.SwitchToNextFrame);
		this.cachedInputs = new int[this.inputs.Length];
	}

	// Token: 0x06002726 RID: 10022 RVA: 0x000F722C File Offset: 0x000F542C
	public override void ResetState()
	{
		base.ResetState();
		base.CancelInvoke(this.animationLoopAction);
	}

	// Token: 0x06002727 RID: 10023 RVA: 0x000F7240 File Offset: 0x000F5440
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateHasPower(inputAmount, inputSlot);
			return;
		}
		if (inputSlot > 0)
		{
			bool b = false;
			for (int i = 1; i < this.cachedInputs.Length; i++)
			{
				if (this.cachedInputs[i] >= this.powerConsumption)
				{
					b = true;
					break;
				}
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved9, b, false, true);
		}
	}

	// Token: 0x06002728 RID: 10024 RVA: 0x000F7294 File Offset: 0x000F5494
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (inputSlot >= 0 && inputSlot < this.cachedInputs.Length)
		{
			this.cachedInputs[inputSlot] = inputAmount;
		}
		base.UpdateFromInput(inputAmount, inputSlot);
		if (inputSlot > 0)
		{
			if (inputAmount > 0)
			{
				this.inputFrameHistory.Remove(inputSlot);
				this.inputFrameHistory.Add(inputSlot);
			}
			else
			{
				this.inputFrameHistory.Remove(inputSlot);
			}
		}
		int num = 0;
		int num2 = -1;
		if (base.HasFlag(global::BaseEntity.Flags.Reserved9))
		{
			for (int i = 1; i < this.cachedInputs.Length; i++)
			{
				int num3 = this.cachedInputs[i];
				if (num3 > num)
				{
					num = num3;
					num2 = i - 1;
				}
				else if (num3 == num && num3 > 0)
				{
					int item = num2 + 1;
					if (this.inputFrameHistory.IndexOf(i) > this.inputFrameHistory.IndexOf(item))
					{
						num2 = i - 1;
					}
				}
			}
		}
		if (inputSlot == 0 && this.cachedInputs[0] != inputAmount)
		{
			this.cachedInputs[0] = inputAmount;
		}
		bool flag = base.HasFlag(global::BaseEntity.Flags.Reserved8);
		if (flag && inputSlot == 0)
		{
			this.cachedInputs[0] = inputAmount;
			if (!this.isAnimating)
			{
				base.InvokeRepeating(this.animationLoopAction, this.animationSpeed, this.animationSpeed);
				this.isAnimating = true;
			}
			if (num2 >= 0)
			{
				this.currentFrame = num2;
				base.ClientRPC(global::RpcTarget.NetworkGroup("SetFrame"), this.currentFrame);
			}
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved9))
		{
			bool flag2 = !flag && inputSlot == 0;
			bool flag3 = inputSlot > 0 && inputSlot - 1 == num2;
			bool flag4 = inputAmount == 0 && num2 != this.currentFrame && !flag;
			if (flag2 || flag3 || flag4)
			{
				this.currentFrame = num2;
				if (this.isAnimating && flag)
				{
					base.CancelInvoke(this.animationLoopAction);
					base.InvokeRepeating(this.animationLoopAction, this.animationSpeed, this.animationSpeed);
				}
				base.ClientRPC(global::RpcTarget.NetworkGroup("SetFrame"), this.currentFrame);
				if (this.isAnimating && !flag)
				{
					base.CancelInvoke(this.animationLoopAction);
					this.isAnimating = false;
				}
			}
		}
		if (this.isAnimating && !flag)
		{
			base.CancelInvoke(this.animationLoopAction);
			this.isAnimating = false;
			this.MarkDirty();
		}
	}

	// Token: 0x06002729 RID: 10025 RVA: 0x000F74A8 File Offset: 0x000F56A8
	public override int DesiredPower(int inputIndex = 0)
	{
		if (inputIndex == 0)
		{
			return this.powerConsumption;
		}
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			return this.powerConsumption;
		}
		return 0;
	}

	// Token: 0x0600272A RID: 10026 RVA: 0x000F74CC File Offset: 0x000F56CC
	private void SwitchToFrame(int index)
	{
		if (index < 0 || index >= this.paintableSources.Length)
		{
			return;
		}
		int num = this.currentFrame;
		this.currentFrame = index;
		if (this.currentFrame != num && this.textureIDs[this.currentFrame] != 0U)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("SetFrame"), this.currentFrame);
		}
	}

	// Token: 0x0600272B RID: 10027 RVA: 0x000F7528 File Offset: 0x000F5728
	private void SwitchToNextFrame()
	{
		int index = (this.currentFrame + 1) % this.paintableSources.Length;
		this.SwitchToFrame(index);
	}

	// Token: 0x0600272C RID: 10028 RVA: 0x000F7550 File Offset: 0x000F5750
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		List<ProtoBuf.NeonSign.Lights> list = Facepunch.Pool.Get<List<ProtoBuf.NeonSign.Lights>>();
		if (this.frameLighting != null)
		{
			foreach (ProtoBuf.NeonSign.Lights lights in this.frameLighting)
			{
				list.Add(lights.Copy());
			}
		}
		info.msg.neonSign = Facepunch.Pool.Get<ProtoBuf.NeonSign>();
		info.msg.neonSign.frameLighting = list;
		info.msg.neonSign.currentFrame = this.currentFrame;
		info.msg.neonSign.animationSpeed = this.animationSpeed;
	}

	// Token: 0x0600272D RID: 10029 RVA: 0x000F760C File Offset: 0x000F580C
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	public void SetAnimationSpeed(global::BaseEntity.RPCMessage msg)
	{
		float f = Mathf.Clamp(msg.read.Float(), 0.5f, 5f);
		if (f.IsNaN())
		{
			return;
		}
		this.animationSpeed = f;
		if (this.isAnimating)
		{
			base.CancelInvoke(this.animationLoopAction);
			base.InvokeRepeating(this.animationLoopAction, this.animationSpeed, this.animationSpeed);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600272E RID: 10030 RVA: 0x000F7678 File Offset: 0x000F5878
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void UpdateNeonColors(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanUpdateSign(msg.player))
		{
			return;
		}
		int num = msg.read.Int32();
		if (num < 0 || num >= this.paintableSources.Length)
		{
			return;
		}
		this.EnsureInitialized();
		this.frameLighting[num].topLeft = global::NeonSign.ClampColor(msg.read.Color());
		this.frameLighting[num].topRight = global::NeonSign.ClampColor(msg.read.Color());
		this.frameLighting[num].bottomLeft = global::NeonSign.ClampColor(msg.read.Color());
		this.frameLighting[num].bottomRight = global::NeonSign.ClampColor(msg.read.Color());
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600272F RID: 10031 RVA: 0x000F7744 File Offset: 0x000F5944
	public new void EnsureInitialized()
	{
		if (this.frameLighting == null)
		{
			this.frameLighting = Facepunch.Pool.Get<List<ProtoBuf.NeonSign.Lights>>();
		}
		while (this.frameLighting.Count < this.paintableSources.Length)
		{
			ProtoBuf.NeonSign.Lights lights = Facepunch.Pool.Get<ProtoBuf.NeonSign.Lights>();
			lights.topLeft = Color.clear;
			lights.topRight = Color.clear;
			lights.bottomLeft = Color.clear;
			lights.bottomRight = Color.clear;
			this.frameLighting.Add(lights);
		}
	}

	// Token: 0x06002730 RID: 10032 RVA: 0x000F77BC File Offset: 0x000F59BC
	private static Color ClampColor(Color color)
	{
		return new Color(color.r.IsNaN() ? 0f : Mathf.Clamp01(color.r), color.g.IsNaN() ? 0f : Mathf.Clamp01(color.g), color.b.IsNaN() ? 0f : Mathf.Clamp01(color.b), color.a.IsNaN() ? 0f : Mathf.Clamp01(color.a));
	}

	// Token: 0x04001533 RID: 5427
	private const float FastSpeed = 0.5f;

	// Token: 0x04001534 RID: 5428
	private const float MediumSpeed = 1f;

	// Token: 0x04001535 RID: 5429
	private const float SlowSpeed = 2f;

	// Token: 0x04001536 RID: 5430
	private const float MinSpeed = 0.5f;

	// Token: 0x04001537 RID: 5431
	private const float MaxSpeed = 5f;

	// Token: 0x04001538 RID: 5432
	[Header("Neon Sign")]
	public Light topLeft;

	// Token: 0x04001539 RID: 5433
	public Light topRight;

	// Token: 0x0400153A RID: 5434
	public Light bottomLeft;

	// Token: 0x0400153B RID: 5435
	public Light bottomRight;

	// Token: 0x0400153C RID: 5436
	public float lightIntensity = 2f;

	// Token: 0x0400153D RID: 5437
	[Range(1f, 100f)]
	public int powerConsumption = 10;

	// Token: 0x0400153E RID: 5438
	public Material activeMaterial;

	// Token: 0x0400153F RID: 5439
	public Material inactiveMaterial;

	// Token: 0x04001540 RID: 5440
	public float animationSpeed = 1f;

	// Token: 0x04001541 RID: 5441
	public int currentFrame;

	// Token: 0x04001542 RID: 5442
	public List<ProtoBuf.NeonSign.Lights> frameLighting;

	// Token: 0x04001543 RID: 5443
	public const global::BaseEntity.Flags Flag_HasAuxPower = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04001544 RID: 5444
	public bool isAnimating;

	// Token: 0x04001545 RID: 5445
	public Action animationLoopAction;

	// Token: 0x04001546 RID: 5446
	private int[] cachedInputs;

	// Token: 0x04001547 RID: 5447
	private readonly List<int> inputFrameHistory = new List<int>();

	// Token: 0x04001548 RID: 5448
	public global::AmbienceEmitter ambientSoundEmitter;

	// Token: 0x04001549 RID: 5449
	public global::SoundDefinition switchSoundDef;
}
