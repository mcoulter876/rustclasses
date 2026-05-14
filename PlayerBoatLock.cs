using System;
using Rust;
using UnityEngine;

// Token: 0x020007DC RID: 2012
public class PlayerBoatLock
{
	// Token: 0x17000557 RID: 1367
	// (get) Token: 0x06004793 RID: 18323 RVA: 0x001A70F0 File Offset: 0x001A52F0
	public bool HasALock
	{
		get
		{
			return this.isServer && !string.IsNullOrEmpty(this.Code);
		}
	}

	// Token: 0x06004794 RID: 18324 RVA: 0x001A710C File Offset: 0x001A530C
	public PlayerBoatLock(global::SteeringWheel owner, bool isServer)
	{
		this.owningWheel = owner;
		this.isServer = isServer;
	}

	// Token: 0x06004795 RID: 18325 RVA: 0x001A7138 File Offset: 0x001A5338
	public bool CodeEntryBlocked(global::BasePlayer player)
	{
		return !this.HasALock || (!this.HasLockPermission(player) && this.owningWheel != null && this.owningWheel.HasFlag(global::BaseEntity.Flags.Reserved10));
	}

	// Token: 0x06004796 RID: 18326 RVA: 0x001A7170 File Offset: 0x001A5370
	public void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.steeringWheel != null)
		{
			this.Code = info.msg.steeringWheel.lockCode;
		}
		if (this.Code == null)
		{
			this.Code = "";
		}
	}

	// Token: 0x06004797 RID: 18327 RVA: 0x001A71A8 File Offset: 0x001A53A8
	public bool HasLockPermission(global::BasePlayer player)
	{
		return player.IsValid() && !player.IsDead() && (!this.HasALock || this.owningWheel.Privilege.IsAuthed(player));
	}

	// Token: 0x17000558 RID: 1368
	// (get) Token: 0x06004798 RID: 18328 RVA: 0x001A71D8 File Offset: 0x001A53D8
	// (set) Token: 0x06004799 RID: 18329 RVA: 0x001A71E0 File Offset: 0x001A53E0
	public string Code { get; set; } = "";

	// Token: 0x0600479A RID: 18330 RVA: 0x001A71EC File Offset: 0x001A53EC
	public void PostServerLoad()
	{
		this.owningWheel.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
	}

	// Token: 0x0600479B RID: 18331 RVA: 0x001A7204 File Offset: 0x001A5404
	public bool TryAddALock(string code, global::BasePlayer player)
	{
		if (!this.isServer)
		{
			return false;
		}
		if (this.owningWheel.IsDead())
		{
			return false;
		}
		if (this.TrySetNewCode(code, player))
		{
			this.DoEffect((this.owningWheel != null) ? this.owningWheel.effectLocked.resourcePath : null);
		}
		return this.HasALock;
	}

	// Token: 0x0600479C RID: 18332 RVA: 0x001A7264 File Offset: 0x001A5464
	public bool IsValidLockCode(string code)
	{
		return code != null && code.Length == 4 && code.IsNumeric();
	}

	// Token: 0x0600479D RID: 18333 RVA: 0x001A727C File Offset: 0x001A547C
	public bool TrySetNewCode(string newCode, global::BasePlayer player)
	{
		if (!this.IsValidLockCode(newCode))
		{
			return false;
		}
		this.Code = newCode;
		this.owningWheel.Privilege.AddPlayer(player);
		this.owningWheel.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x0600479E RID: 18334 RVA: 0x001A72B0 File Offset: 0x001A54B0
	public void RemoveLock()
	{
		if (!this.isServer)
		{
			return;
		}
		if (!this.HasALock)
		{
			return;
		}
		this.Code = "";
		this.owningWheel.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600479F RID: 18335 RVA: 0x001A72DC File Offset: 0x001A54DC
	public bool TryOpenWithCode(global::BasePlayer player, string codeEntered)
	{
		if (this.CodeEntryBlocked(player))
		{
			return false;
		}
		if (!(codeEntered == this.Code))
		{
			if (Time.realtimeSinceStartup > this.lastWrongTime + 60f)
			{
				this.wrongCodes = 0;
			}
			this.DoEffect((this.owningWheel != null) ? this.owningWheel.effectDenied.resourcePath : null);
			this.DoEffect((this.owningWheel != null) ? this.owningWheel.effectShock.resourcePath : null);
			player.Hurt((float)(this.wrongCodes + 1) * 5f, Rust.DamageType.ElectricShock, this.owningWheel, false);
			this.wrongCodes++;
			if (this.wrongCodes > 5)
			{
				player.ShowToast(global::GameTip.Styles.Red_Normal, global::CodeLock.blockwarning, false, Array.Empty<string>());
			}
			if ((float)this.wrongCodes >= global::CodeLock.maxFailedAttempts)
			{
				this.owningWheel.SetFlag(global::BaseEntity.Flags.Reserved10, true, false, true);
				this.owningWheel.Invoke(new Action(this.ClearCodeEntryBlocked), global::CodeLock.lockoutCooldown);
			}
			this.lastWrongTime = Time.realtimeSinceStartup;
			return false;
		}
		this.DoEffect((this.owningWheel != null) ? this.owningWheel.effectUnlocked.resourcePath : null);
		this.wrongCodes = 0;
		this.owningWheel.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x060047A0 RID: 18336 RVA: 0x001A743C File Offset: 0x001A563C
	private void ClearCodeEntryBlocked()
	{
		this.owningWheel.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		this.wrongCodes = 0;
	}

	// Token: 0x060047A1 RID: 18337 RVA: 0x001A7458 File Offset: 0x001A5658
	public void Save(global::BaseNetworkable.SaveInfo info)
	{
		info.msg.steeringWheel.hasLock = this.HasALock;
		if (info.forDisk)
		{
			info.msg.steeringWheel.lockCode = this.Code;
		}
	}

	// Token: 0x060047A2 RID: 18338 RVA: 0x001A7490 File Offset: 0x001A5690
	internal void DoEffect(string effect)
	{
		if (this.owningWheel == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(effect))
		{
			return;
		}
		global::Effect.server.Run(effect, this.owningWheel, 0U, this.owningWheel.EffectLocation.localPosition, Vector3.forward, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x040033F4 RID: 13300
	private readonly bool isServer;

	// Token: 0x040033F5 RID: 13301
	private readonly global::SteeringWheel owningWheel;

	// Token: 0x040033F6 RID: 13302
	public const global::BaseEntity.Flags FLAG_CODE_ENTRY_BLOCKED = global::BaseEntity.Flags.Reserved10;

	// Token: 0x040033F8 RID: 13304
	private int wrongCodes;

	// Token: 0x040033F9 RID: 13305
	private float lastWrongTime = float.NegativeInfinity;
}
