using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x020009B6 RID: 2486
public class ModularCarCodeLock
{
	// Token: 0x17000616 RID: 1558
	// (get) Token: 0x06005077 RID: 20599 RVA: 0x001D048C File Offset: 0x001CE68C
	public bool HasALock
	{
		get
		{
			return this.isServer && !string.IsNullOrEmpty(this.Code);
		}
	}

	// Token: 0x17000617 RID: 1559
	// (get) Token: 0x06005078 RID: 20600 RVA: 0x001D04A8 File Offset: 0x001CE6A8
	public bool CentralLockingIsOn
	{
		get
		{
			return this.owner != null && this.owner.HasFlag(global::BaseEntity.Flags.Reserved2);
		}
	}

	// Token: 0x17000618 RID: 1560
	// (get) Token: 0x06005079 RID: 20601 RVA: 0x001D04CC File Offset: 0x001CE6CC
	public IList<ulong> WhitelistPlayers
	{
		get
		{
			return this.whitelistPlayers.AsReadOnly();
		}
	}

	// Token: 0x0600507A RID: 20602 RVA: 0x001D04DC File Offset: 0x001CE6DC
	public ModularCarCodeLock(global::ModularCar owner, bool isServer)
	{
		this.owner = owner;
		this.isServer = isServer;
		if (isServer)
		{
			this.CheckEnableCentralLocking();
		}
	}

	// Token: 0x0600507B RID: 20603 RVA: 0x001D051C File Offset: 0x001CE71C
	public bool PlayerCanDestroyLock(global::BaseVehicleModule viaModule)
	{
		return this.HasALock && viaModule.healthFraction <= 0.2f;
	}

	// Token: 0x0600507C RID: 20604 RVA: 0x001D0538 File Offset: 0x001CE738
	public bool CodeEntryBlocked(global::BasePlayer player)
	{
		return !this.HasALock || (!this.HasLockPermission(player) && this.owner != null && this.owner.HasFlag(global::BaseEntity.Flags.Reserved10));
	}

	// Token: 0x0600507D RID: 20605 RVA: 0x001D0570 File Offset: 0x001CE770
	public void Load(global::BaseNetworkable.LoadInfo info)
	{
		this.Code = info.msg.modularCar.lockCode;
		if (this.Code == null)
		{
			this.Code = "";
		}
		this.whitelistPlayers.Clear();
		this.whitelistPlayers.AddRange(info.msg.modularCar.whitelistUsers);
	}

	// Token: 0x0600507E RID: 20606 RVA: 0x001D05CC File Offset: 0x001CE7CC
	public bool HasLockPermission(ulong steamId)
	{
		return !this.HasALock || this.whitelistPlayers.Contains(steamId);
	}

	// Token: 0x0600507F RID: 20607 RVA: 0x001D05E4 File Offset: 0x001CE7E4
	public bool HasLockPermission(global::BasePlayer player)
	{
		if (!player.IsValid() || player.IsDead())
		{
			return false;
		}
		object obj = Interface.CallHook("CanLock", player, this.owner, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.HasLockPermission(player.userID);
	}

	// Token: 0x06005080 RID: 20608 RVA: 0x001D0638 File Offset: 0x001CE838
	public bool PlayerCanUseThis(global::BasePlayer player, global::ModularCarCodeLock.LockType lockType)
	{
		return (lockType == global::ModularCarCodeLock.LockType.Door && !this.CentralLockingIsOn) || this.HasLockPermission(player);
	}

	// Token: 0x17000619 RID: 1561
	// (get) Token: 0x06005081 RID: 20609 RVA: 0x001D0650 File Offset: 0x001CE850
	// (set) Token: 0x06005082 RID: 20610 RVA: 0x001D0658 File Offset: 0x001CE858
	public string Code { get; private set; } = "";

	// Token: 0x06005083 RID: 20611 RVA: 0x001D0664 File Offset: 0x001CE864
	public void PostServerLoad()
	{
		this.owner.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		this.CheckEnableCentralLocking();
	}

	// Token: 0x06005084 RID: 20612 RVA: 0x001D0680 File Offset: 0x001CE880
	public bool CanHaveALock()
	{
		object obj = Interface.CallHook("OnVehicleLockableCheck", this);
		if (obj != null)
		{
			return obj is bool && (bool)obj;
		}
		return !this.owner.IsDead() && this.owner.HasDriverMountPoints();
	}

	// Token: 0x06005085 RID: 20613 RVA: 0x001D06CC File Offset: 0x001CE8CC
	public bool TryAddALock(string code, ulong userID)
	{
		if (!this.isServer)
		{
			return false;
		}
		if (this.owner.IsDead())
		{
			return false;
		}
		this.TrySetNewCode(code, userID);
		return this.HasALock;
	}

	// Token: 0x06005086 RID: 20614 RVA: 0x001D06F8 File Offset: 0x001CE8F8
	public bool IsValidLockCode(string code)
	{
		return code != null && code.Length == 4 && code.IsNumeric();
	}

	// Token: 0x06005087 RID: 20615 RVA: 0x001D0710 File Offset: 0x001CE910
	public bool TrySetNewCode(string newCode, ulong userID)
	{
		if (!this.IsValidLockCode(newCode))
		{
			return false;
		}
		this.Code = newCode;
		this.whitelistPlayers.Clear();
		this.whitelistPlayers.Add(userID);
		this.owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x06005088 RID: 20616 RVA: 0x001D0748 File Offset: 0x001CE948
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
		this.owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06005089 RID: 20617 RVA: 0x001D0774 File Offset: 0x001CE974
	public bool TryOpenWithCode(global::BasePlayer player, string codeEntered)
	{
		object obj = Interface.CallHook("CanUnlock", player, this, codeEntered);
		if (obj is bool)
		{
			return (bool)obj;
		}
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
			player.Hurt((float)(this.wrongCodes + 1) * 5f, Rust.DamageType.ElectricShock, this.owner, false);
			this.wrongCodes++;
			if (this.wrongCodes > 5)
			{
				player.ShowToast(global::GameTip.Styles.Red_Normal, global::CodeLock.blockwarning, false, Array.Empty<string>());
			}
			if ((float)this.wrongCodes >= global::CodeLock.maxFailedAttempts)
			{
				this.owner.SetFlag(global::BaseEntity.Flags.Reserved10, true, false, true);
				this.owner.Invoke(new Action(this.ClearCodeEntryBlocked), global::CodeLock.lockoutCooldown);
			}
			this.lastWrongTime = Time.realtimeSinceStartup;
			return false;
		}
		if (this.TryAddPlayer(player.userID))
		{
			this.wrongCodes = 0;
		}
		this.owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x0600508A RID: 20618 RVA: 0x001D0890 File Offset: 0x001CEA90
	private void ClearCodeEntryBlocked()
	{
		this.owner.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		this.wrongCodes = 0;
	}

	// Token: 0x0600508B RID: 20619 RVA: 0x001D08AC File Offset: 0x001CEAAC
	public void CheckEnableCentralLocking()
	{
		if (this.CentralLockingIsOn)
		{
			return;
		}
		bool flag = false;
		foreach (global::BaseVehicleModule baseVehicleModule in this.owner.AttachedModuleEntities)
		{
			global::VehicleModuleSeating vehicleModuleSeating = baseVehicleModule as global::VehicleModuleSeating;
			if (vehicleModuleSeating != null && vehicleModuleSeating.HasADriverSeat() && vehicleModuleSeating.AnyMounted())
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			this.owner.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		}
	}

	// Token: 0x0600508C RID: 20620 RVA: 0x001D093C File Offset: 0x001CEB3C
	public void ToggleCentralLocking()
	{
		this.owner.SetFlag(global::BaseEntity.Flags.Reserved2, !this.CentralLockingIsOn, false, true);
	}

	// Token: 0x0600508D RID: 20621 RVA: 0x001D095C File Offset: 0x001CEB5C
	public void Save(global::BaseNetworkable.SaveInfo info)
	{
		info.msg.modularCar.hasLock = this.HasALock;
		if (info.forDisk)
		{
			info.msg.modularCar.lockCode = this.Code;
		}
		info.msg.modularCar.whitelistUsers = Pool.Get<List<ulong>>();
		info.msg.modularCar.whitelistUsers.AddRange(this.whitelistPlayers);
	}

	// Token: 0x0600508E RID: 20622 RVA: 0x001D09D0 File Offset: 0x001CEBD0
	public bool TryAddPlayer(ulong userID)
	{
		if (!this.whitelistPlayers.Contains(userID))
		{
			this.whitelistPlayers.Add(userID);
			return true;
		}
		return false;
	}

	// Token: 0x0600508F RID: 20623 RVA: 0x001D09F0 File Offset: 0x001CEBF0
	public bool TryRemovePlayer(ulong userID)
	{
		return this.whitelistPlayers.Remove(userID);
	}

	// Token: 0x04003E6E RID: 15982
	private readonly bool isServer;

	// Token: 0x04003E6F RID: 15983
	public readonly global::ModularCar owner;

	// Token: 0x04003E70 RID: 15984
	public const global::BaseEntity.Flags FLAG_CENTRAL_LOCKING = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04003E71 RID: 15985
	public const global::BaseEntity.Flags FLAG_CODE_ENTRY_BLOCKED = global::BaseEntity.Flags.Reserved10;

	// Token: 0x04003E72 RID: 15986
	public const float LOCK_DESTROY_HEALTH = 0.2f;

	// Token: 0x04003E73 RID: 15987
	private List<ulong> whitelistPlayers = new List<ulong>();

	// Token: 0x04003E75 RID: 15989
	private int wrongCodes;

	// Token: 0x04003E76 RID: 15990
	private float lastWrongTime = float.NegativeInfinity;

	// Token: 0x020009B7 RID: 2487
	public enum LockType
	{
		// Token: 0x04003E78 RID: 15992
		Door,
		// Token: 0x04003E79 RID: 15993
		General
	}
}
