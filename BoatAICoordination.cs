using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x0200054B RID: 1355
public static class BoatAICoordination
{
	// Token: 0x06003DFD RID: 15869 RVA: 0x00179B08 File Offset: 0x00177D08
	public static int GetNextGroupId()
	{
		return global::BoatAICoordination._nextGroupId++;
	}

	// Token: 0x06003DFE RID: 15870 RVA: 0x00179B18 File Offset: 0x00177D18
	public static void Register(global::BoatAI boat)
	{
		global::BoatAICoordination.ActiveBoats.Add(boat);
	}

	// Token: 0x06003DFF RID: 15871 RVA: 0x00179B28 File Offset: 0x00177D28
	public static void Unregister(global::BoatAI boat)
	{
		global::BoatAICoordination.ActiveBoats.Remove(boat);
		using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
		{
			foreach (KeyValuePair<global::BaseEntity, global::BoatAI> keyValuePair in global::BoatAICoordination.TargetClaims)
			{
				if (keyValuePair.Value == boat)
				{
					pooledList.Add(keyValuePair.Key);
				}
			}
			foreach (global::BaseEntity key in pooledList)
			{
				global::BoatAICoordination.TargetClaims.Remove(key);
			}
		}
	}

	// Token: 0x06003E00 RID: 15872 RVA: 0x00179BFC File Offset: 0x00177DFC
	public static bool TryClaimTarget(global::BoatAI boat, global::BasePlayer ply)
	{
		if (global::BoatAI.PRINT_DEBUGS)
		{
			Debug.Log("BoatAI " + boat.name + " is trying to claim target " + ply.displayName);
		}
		global::BaseEntity claimEntity = global::BoatAICoordination.GetClaimEntity(ply);
		if (claimEntity == null)
		{
			return false;
		}
		if (!global::BoatAICoordination.TargetClaims.ContainsKey(claimEntity))
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.Log(boat.name + " claimed entity " + claimEntity.name);
			}
			global::BoatAICoordination.TargetClaims[claimEntity] = boat;
			return true;
		}
		return false;
	}

	// Token: 0x06003E01 RID: 15873 RVA: 0x00179C80 File Offset: 0x00177E80
	public static void ReleaseClaim(global::BoatAI boat, global::BasePlayer ply)
	{
		global::BaseEntity claimEntity = global::BoatAICoordination.GetClaimEntity(ply);
		if (claimEntity == null)
		{
			return;
		}
		global::BoatAI x;
		if (!global::BoatAICoordination.TargetClaims.TryGetValue(claimEntity, out x))
		{
			return;
		}
		if (x != boat)
		{
			return;
		}
		global::BoatAICoordination.TargetClaims.Remove(claimEntity);
		if (global::BoatAI.PRINT_DEBUGS)
		{
			Debug.Log(boat.name + " released entity " + claimEntity.name);
		}
		global::BoatAI boatAI = global::BoatAICoordination.FindFreeBoatWithSameTarget(boat, ply);
		if (boatAI)
		{
			boatAI.OnTargetClaimAvailable(ply);
		}
	}

	// Token: 0x06003E02 RID: 15874 RVA: 0x00179D00 File Offset: 0x00177F00
	private static global::BaseEntity GetClaimEntity(global::BasePlayer ply)
	{
		if (ply == null)
		{
			return null;
		}
		if (ply.isMounted)
		{
			global::BaseMountable mounted = ply.GetMounted();
			if (mounted != null)
			{
				return mounted;
			}
		}
		return ply;
	}

	// Token: 0x06003E03 RID: 15875 RVA: 0x00179D34 File Offset: 0x00177F34
	public static bool IsTargetClaimed(global::BasePlayer ply)
	{
		global::BaseEntity claimEntity = global::BoatAICoordination.GetClaimEntity(ply);
		return !(claimEntity == null) && global::BoatAICoordination.TargetClaims.ContainsKey(claimEntity);
	}

	// Token: 0x06003E04 RID: 15876 RVA: 0x00179D60 File Offset: 0x00177F60
	public static bool IsTargetClaimedByAnotherGroup(global::BoatAI currentBoat, global::BasePlayer ply)
	{
		global::BaseEntity claimEntity = global::BoatAICoordination.GetClaimEntity(ply);
		global::BoatAI boatAI;
		return !(claimEntity == null) && global::BoatAICoordination.TargetClaims.TryGetValue(claimEntity, out boatAI) && currentBoat.GroupId != boatAI.GroupId;
	}

	// Token: 0x06003E05 RID: 15877 RVA: 0x00179DA4 File Offset: 0x00177FA4
	private static global::BoatAI FindFreeBoatWithSameTarget(global::BoatAI currentBoat, global::BasePlayer ply)
	{
		foreach (global::BoatAI boatAI in global::BoatAICoordination.ActiveBoats)
		{
			global::BoatAI x;
			if (!(currentBoat == boatAI) && (!global::BoatAICoordination.TargetClaims.TryGetValue(global::BoatAICoordination.GetClaimEntity(ply), out x) || !(x == boatAI)))
			{
				global::PlayerTarget playerTarget = boatAI.ActiveTarget as global::PlayerTarget;
				if (playerTarget != null && playerTarget.Player.userID.Get() == ply.userID.Get())
				{
					return boatAI;
				}
			}
		}
		return null;
	}

	// Token: 0x06003E06 RID: 15878 RVA: 0x00179E4C File Offset: 0x0017804C
	public static void AddToGroup(global::BoatAI boat, int groupId)
	{
		ListHashSet<global::BoatAI> listHashSet;
		if (!global::BoatAICoordination.Groups.TryGetValue(groupId, out listHashSet))
		{
			listHashSet = new ListHashSet<global::BoatAI>();
			global::BoatAICoordination.Groups[groupId] = listHashSet;
		}
		listHashSet.Add(boat);
		boat.OnGroupChanged(groupId);
	}

	// Token: 0x06003E07 RID: 15879 RVA: 0x00179E88 File Offset: 0x00178088
	public static void RemoveFromGroup(global::BoatAI boat, int groupId)
	{
		ListHashSet<global::BoatAI> listHashSet;
		if (global::BoatAICoordination.Groups.TryGetValue(groupId, out listHashSet))
		{
			if (listHashSet == null)
			{
				return;
			}
			if (!listHashSet.Contains(boat))
			{
				return;
			}
			listHashSet.Remove(boat);
			boat.OnGroupChanged(-1);
		}
	}

	// Token: 0x06003E08 RID: 15880 RVA: 0x00179EC4 File Offset: 0x001780C4
	public static ListHashSet<global::BoatAI> GetGroupMembers(int groupId)
	{
		ListHashSet<global::BoatAI> result;
		if (global::BoatAICoordination.Groups.TryGetValue(groupId, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06003E09 RID: 15881 RVA: 0x00179EE4 File Offset: 0x001780E4
	public static void WipeCoordination()
	{
		global::BoatAICoordination.ActiveBoats.Clear();
		global::BoatAICoordination.TargetClaims.Clear();
		global::BoatAICoordination.Groups.Clear();
		global::BoatAICoordination._nextGroupId = 1;
	}

	// Token: 0x040028D2 RID: 10450
	private static readonly HashSet<global::BoatAI> ActiveBoats = new HashSet<global::BoatAI>();

	// Token: 0x040028D3 RID: 10451
	private static readonly Dictionary<global::BaseEntity, global::BoatAI> TargetClaims = new Dictionary<global::BaseEntity, global::BoatAI>();

	// Token: 0x040028D4 RID: 10452
	private static readonly Dictionary<int, ListHashSet<global::BoatAI>> Groups = new Dictionary<int, ListHashSet<global::BoatAI>>();

	// Token: 0x040028D5 RID: 10453
	private static int _nextGroupId = 1;
}
