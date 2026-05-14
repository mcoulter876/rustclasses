using System;
using Network;
using Rust;
using UnityEngine;

// Token: 0x02000263 RID: 611
public class PetBrain : global::BaseAIBrain
{
	// Token: 0x060027FD RID: 10237 RVA: 0x000FC6B8 File Offset: 0x000FA8B8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PetBrain.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060027FE RID: 10238 RVA: 0x000FC6F8 File Offset: 0x000FA8F8
	public override void AddStates()
	{
		base.AddStates();
	}

	// Token: 0x060027FF RID: 10239 RVA: 0x000FC700 File Offset: 0x000FA900
	public override void InitializeAI()
	{
		base.InitializeAI();
		base.ThinkMode = global::AIThinkMode.Interval;
		this.thinkRate = 0.25f;
		base.PathFinder = new global::HumanPathFinder();
		((global::HumanPathFinder)base.PathFinder).Init(this.GetBaseEntity());
		global::PetBrain.Count++;
	}

	// Token: 0x06002800 RID: 10240 RVA: 0x000FC754 File Offset: 0x000FA954
	public override void OnDestroy()
	{
		base.OnDestroy();
		global::PetBrain.Count--;
	}

	// Token: 0x06002801 RID: 10241 RVA: 0x000FC768 File Offset: 0x000FA968
	public override void Think(float delta)
	{
		base.Think(delta);
		if (global::PetBrain.DrownInDeepWater)
		{
			global::BaseCombatEntity baseCombatEntity = this.GetBaseEntity() as global::BaseCombatEntity;
			if (baseCombatEntity != null && baseCombatEntity.WaterFactor() > 0.85f && !baseCombatEntity.IsDestroyed)
			{
				baseCombatEntity.Hurt(delta * (baseCombatEntity.MaxHealth() / global::PetBrain.DrownTimer), Rust.DamageType.Drowned, null, true);
			}
		}
		this.EvaluateLoadDefaultDesignTriggers();
	}

	// Token: 0x06002802 RID: 10242 RVA: 0x000FC7CC File Offset: 0x000FA9CC
	private bool EvaluateLoadDefaultDesignTriggers()
	{
		if (this.loadedDesignIndex == 0)
		{
			return true;
		}
		bool flag = false;
		if (global::PetBrain.IdleWhenOwnerOfflineOrDead)
		{
			flag = ((global::PetBrain.IdleWhenOwnerOfflineOrDead && base.OwningPlayer == null) || base.OwningPlayer.IsSleeping() || base.OwningPlayer.IsDead());
		}
		if (global::PetBrain.IdleWhenOwnerMounted && !flag)
		{
			flag = (base.OwningPlayer != null && base.OwningPlayer.isMounted);
		}
		if (base.OwningPlayer != null && Vector3.Distance(base.transform.position, base.OwningPlayer.transform.position) > global::PetBrain.ControlDistance)
		{
			flag = true;
		}
		if (flag)
		{
			base.LoadDefaultAIDesign();
			return true;
		}
		return false;
	}

	// Token: 0x06002803 RID: 10243 RVA: 0x000FC888 File Offset: 0x000FAA88
	public override void OnAIDesignLoadedAtIndex(int index)
	{
		base.OnAIDesignLoadedAtIndex(index);
		global::BaseEntity baseEntity = this.GetBaseEntity();
		if (baseEntity != null)
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(baseEntity.OwnerID);
			if (basePlayer != null)
			{
				basePlayer.SendClientPetStateIndex();
			}
			baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("OnCommandGiven"));
		}
	}

	// Token: 0x040015F4 RID: 5620
	[Header("Audio")]
	public global::SoundDefinition CommandGivenVocalSFX;

	// Token: 0x040015F5 RID: 5621
	[ServerVar]
	public static bool DrownInDeepWater = true;

	// Token: 0x040015F6 RID: 5622
	[ServerVar]
	public static bool IdleWhenOwnerOfflineOrDead = true;

	// Token: 0x040015F7 RID: 5623
	[ServerVar]
	public static bool IdleWhenOwnerMounted = true;

	// Token: 0x040015F8 RID: 5624
	[ServerVar]
	public static float DrownTimer = 15f;

	// Token: 0x040015F9 RID: 5625
	[ReplicatedVar]
	public static float ControlDistance = 100f;

	// Token: 0x040015FA RID: 5626
	public static int Count;
}
