using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x020004BC RID: 1212
public class BasePet : global::NPCPlayer, global::IThinker
{
	// Token: 0x1700041F RID: 1055
	// (get) Token: 0x06003A48 RID: 14920 RVA: 0x00168D5C File Offset: 0x00166F5C
	// (set) Token: 0x06003A49 RID: 14921 RVA: 0x00168D64 File Offset: 0x00166F64
	public global::PetBrain Brain { get; protected set; }

	// Token: 0x06003A4A RID: 14922 RVA: 0x00168D70 File Offset: 0x00166F70
	public override float StartHealth()
	{
		return this.startHealth;
	}

	// Token: 0x06003A4B RID: 14923 RVA: 0x00168D78 File Offset: 0x00166F78
	public override float StartMaxHealth()
	{
		return this.startHealth;
	}

	// Token: 0x06003A4C RID: 14924 RVA: 0x00168D80 File Offset: 0x00166F80
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		return this._maxHealth;
	}

	// Token: 0x06003A4D RID: 14925 RVA: 0x00168D9C File Offset: 0x00166F9C
	public static void ProcessMovementQueue()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = global::BasePet.movementupdatebudgetms / 1000f;
		while (global::BasePet._movementProcessQueue.Count > 0 && Time.realtimeSinceStartup < realtimeSinceStartup + num)
		{
			global::BasePet basePet = global::BasePet._movementProcessQueue.Dequeue();
			if (basePet != null)
			{
				basePet.DoBudgetedMoveUpdate();
				basePet.inQueue = false;
			}
		}
	}

	// Token: 0x06003A4E RID: 14926 RVA: 0x00168DF8 File Offset: 0x00166FF8
	public void DoBudgetedMoveUpdate()
	{
		if (this.Brain != null)
		{
			this.Brain.DoMovementTick();
		}
	}

	// Token: 0x06003A4F RID: 14927 RVA: 0x00168E14 File Offset: 0x00167014
	public override bool IsLoadBalanced()
	{
		return true;
	}

	// Token: 0x06003A50 RID: 14928 RVA: 0x00168E18 File Offset: 0x00167018
	public override void ServerInit()
	{
		base.ServerInit();
		this.Brain = base.GetComponent<global::PetBrain>();
		if (base.isClient)
		{
			return;
		}
		global::AIThinkManager.AddPet(this);
	}

	// Token: 0x06003A51 RID: 14929 RVA: 0x00168E3C File Offset: 0x0016703C
	public void CreateMapMarker()
	{
		if (this._mapMarkerInstance != null)
		{
			this._mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::GameManager server = global::GameManager.server;
		global::GameObjectRef gameObjectRef = this.mapMarkerPrefab;
		global::BaseEntity baseEntity = server.CreateEntity((gameObjectRef != null) ? gameObjectRef.resourcePath : null, Vector3.zero, Quaternion.identity, true);
		baseEntity.OwnerID = base.OwnerID;
		baseEntity.Spawn();
		baseEntity.SetParent(this, false, false);
		this._mapMarkerInstance = baseEntity;
	}

	// Token: 0x06003A52 RID: 14930 RVA: 0x00168EB0 File Offset: 0x001670B0
	internal override void DoServerDestroy()
	{
		if (this.Brain.OwningPlayer != null)
		{
			this.Brain.OwningPlayer.ClearClientPetLink();
		}
		global::AIThinkManager.RemovePet(this);
		base.DoServerDestroy();
	}

	// Token: 0x06003A53 RID: 14931 RVA: 0x00168EE4 File Offset: 0x001670E4
	public virtual void TryThink()
	{
		base.ServerThink_Internal();
	}

	// Token: 0x06003A54 RID: 14932 RVA: 0x00168EEC File Offset: 0x001670EC
	public override void ServerThink(float delta)
	{
		base.ServerThink(delta);
		if (this.Brain.ShouldServerThink())
		{
			this.Brain.DoThink();
		}
	}

	// Token: 0x06003A55 RID: 14933 RVA: 0x00168F10 File Offset: 0x00167110
	public void ApplyPetStatModifiers()
	{
		if (base.inventory == null)
		{
			return;
		}
		for (int i = 0; i < base.inventory.containerWear.capacity; i++)
		{
			global::Item slot = base.inventory.containerWear.GetSlot(i);
			if (slot != null)
			{
				global::ItemModPetStats component = slot.info.GetComponent<global::ItemModPetStats>();
				if (component != null)
				{
					component.Apply(this);
				}
			}
		}
		this.Heal(this.MaxHealth());
	}

	// Token: 0x06003A56 RID: 14934 RVA: 0x00168F84 File Offset: 0x00167184
	private void OnPhysicsNeighbourChanged()
	{
		if (this.Brain != null && this.Brain.Navigator != null)
		{
			this.Brain.Navigator.ForceToGround();
		}
	}

	// Token: 0x06003A57 RID: 14935 RVA: 0x00168FB8 File Offset: 0x001671B8
	public override void OnMedicalToolApplied(global::BasePlayer fromPlayer, global::ItemDefinition itemDef, global::ItemModConsumable consumable, global::MedicalTool medicalToolEntity, bool canRevive)
	{
		base.OnMedicalToolApplied(fromPlayer, itemDef, consumable, medicalToolEntity, canRevive);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x0400262B RID: 9771
	public static Dictionary<ulong, global::BasePet> ActivePetByOwnerID = new Dictionary<ulong, global::BasePet>();

	// Token: 0x0400262C RID: 9772
	[ServerVar]
	public static bool queuedMovementsAllowed = true;

	// Token: 0x0400262D RID: 9773
	[ServerVar]
	public static bool onlyQueueBaseNavMovements = true;

	// Token: 0x0400262E RID: 9774
	[ServerVar]
	[Help("How many miliseconds to budget for processing pet movements per frame")]
	public static float movementupdatebudgetms = 1f;

	// Token: 0x0400262F RID: 9775
	public float BaseAttackRate = 2f;

	// Token: 0x04002630 RID: 9776
	public float BaseAttackDamge = 20f;

	// Token: 0x04002631 RID: 9777
	public Rust.DamageType AttackDamageType = Rust.DamageType.Slash;

	// Token: 0x04002633 RID: 9779
	public global::GameObjectRef mapMarkerPrefab;

	// Token: 0x04002634 RID: 9780
	private global::BaseEntity _mapMarkerInstance;

	// Token: 0x04002635 RID: 9781
	[HideInInspector]
	[NonSerialized]
	public bool inQueue;

	// Token: 0x04002636 RID: 9782
	public static Queue<global::BasePet> _movementProcessQueue = new Queue<global::BasePet>();
}
