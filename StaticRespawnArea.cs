using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020008B6 RID: 2230
public class StaticRespawnArea : global::SleepingBag
{
	// Token: 0x06004B72 RID: 19314 RVA: 0x001B8880 File Offset: 0x001B6A80
	public override void ServerInit()
	{
		base.ServerInit();
		global::StaticRespawnArea.staticRespawnAreas.Add(this);
	}

	// Token: 0x06004B73 RID: 19315 RVA: 0x001B8894 File Offset: 0x001B6A94
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::StaticRespawnArea.staticRespawnAreas.Remove(this);
	}

	// Token: 0x06004B74 RID: 19316 RVA: 0x001B88A8 File Offset: 0x001B6AA8
	public bool IsAuthed(ulong playerID)
	{
		return !this.requireAuth || this.authorizedUsers.Contains(playerID);
	}

	// Token: 0x06004B75 RID: 19317 RVA: 0x001B88C0 File Offset: 0x001B6AC0
	public void Authorize(ulong playerID)
	{
		this.authorizedUsers.Add(playerID);
	}

	// Token: 0x06004B76 RID: 19318 RVA: 0x001B88D0 File Offset: 0x001B6AD0
	public void Deauthorize(ulong playerID)
	{
		this.authorizedUsers.Remove(playerID);
	}

	// Token: 0x06004B77 RID: 19319 RVA: 0x001B88E0 File Offset: 0x001B6AE0
	public override bool ValidForPlayer(ulong playerID, bool ignoreTimers)
	{
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(playerID);
		return (!(basePlayer != null) || !basePlayer.IsInTutorial) && (ignoreTimers || this.allowHostileSpawns || basePlayer.GetHostileDuration() <= 0f);
	}

	// Token: 0x06004B78 RID: 19320 RVA: 0x001B8924 File Offset: 0x001B6B24
	public override void GetSpawnPos(out Vector3 pos, out Quaternion rot)
	{
		Transform transform = this.spawnAreas[UnityEngine.Random.Range(0, this.spawnAreas.Length)];
		pos = transform.transform.position + this.spawnOffset;
		rot = Quaternion.Euler(0f, transform.transform.rotation.eulerAngles.y, 0f);
	}

	// Token: 0x06004B79 RID: 19321 RVA: 0x001B8990 File Offset: 0x001B6B90
	public override void SetUnlockTime(float newTime)
	{
		this.unlockTime = 0f;
	}

	// Token: 0x06004B7A RID: 19322 RVA: 0x001B89A0 File Offset: 0x001B6BA0
	public override float GetUnlockSeconds(ulong playerID)
	{
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(playerID);
		if (basePlayer == null || this.allowHostileSpawns)
		{
			return base.GetUnlockSeconds(playerID);
		}
		return Mathf.Max(basePlayer.GetHostileDuration(), base.GetUnlockSeconds(playerID));
	}

	// Token: 0x06004B7B RID: 19323 RVA: 0x001B89E0 File Offset: 0x001B6BE0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		if (info.forDisk)
		{
			info.msg.staticRespawn = Pool.Get<StaticRespawnAreaData>();
			info.msg.staticRespawn.authorizedUsers = Pool.Get<List<ulong>>();
			info.msg.staticRespawn.authorizedUsers.AddRange(this.authorizedUsers);
		}
		base.Save(info);
	}

	// Token: 0x06004B7C RID: 19324 RVA: 0x001B8A3C File Offset: 0x001B6C3C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.staticRespawn != null && info.msg.staticRespawn.authorizedUsers != null)
		{
			this.authorizedUsers.Clear();
			foreach (ulong item in info.msg.staticRespawn.authorizedUsers)
			{
				this.authorizedUsers.Add(item);
			}
		}
	}

	// Token: 0x04003808 RID: 14344
	public Transform[] spawnAreas;

	// Token: 0x04003809 RID: 14345
	public bool allowHostileSpawns;

	// Token: 0x0400380A RID: 14346
	public bool requireAuth;

	// Token: 0x0400380B RID: 14347
	[NonSerialized]
	private HashSet<ulong> authorizedUsers = new HashSet<ulong>();

	// Token: 0x0400380C RID: 14348
	public static HashSet<global::StaticRespawnArea> staticRespawnAreas = new HashSet<global::StaticRespawnArea>();
}
