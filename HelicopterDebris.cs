using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x0200089F RID: 2207
public class HelicopterDebris : global::ServerGib
{
	// Token: 0x06004A88 RID: 19080 RVA: 0x001B330C File Offset: 0x001B150C
	public override void ServerInit()
	{
		base.ServerInit();
		this.tooHotUntil = Time.realtimeSinceStartup + 480f;
	}

	// Token: 0x06004A89 RID: 19081 RVA: 0x001B3328 File Offset: 0x001B1528
	public override void PhysicsInit(Mesh mesh)
	{
		base.PhysicsInit(mesh);
		if (base.isServer)
		{
			this.resourceDispenser = base.GetComponent<global::ResourceDispenser>();
			float num = Mathf.Clamp01(base.GetComponent<Rigidbody>().mass / this.massReductionScalar);
			this.resourceDispenser.containedItems = new List<global::ItemAmount>();
			if (num > 0.75f && this.hqMetal != null)
			{
				this.resourceDispenser.containedItems.Add(new global::ItemAmount(this.hqMetal, (float)Mathf.CeilToInt(7f * num)));
			}
			if (num > 0f)
			{
				if (this.metalFragments != null)
				{
					this.resourceDispenser.containedItems.Add(new global::ItemAmount(this.metalFragments, (float)Mathf.CeilToInt(150f * num)));
				}
				if (this.charcoal != null)
				{
					this.resourceDispenser.containedItems.Add(new global::ItemAmount(this.charcoal, (float)Mathf.CeilToInt(80f * num)));
				}
			}
			this.resourceDispenser.Initialize();
		}
	}

	// Token: 0x06004A8A RID: 19082 RVA: 0x001B3438 File Offset: 0x001B1638
	public bool IsTooHot()
	{
		return this.tooHotUntil > Time.realtimeSinceStartup;
	}

	// Token: 0x06004A8B RID: 19083 RVA: 0x001B3448 File Offset: 0x001B1648
	public override void OnAttacked(global::HitInfo info)
	{
		if (this.IsTooHot() && info.WeaponPrefab is global::BaseMelee)
		{
			global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
			if (basePlayer != null)
			{
				global::HitInfo hitInfo = new global::HitInfo();
				hitInfo.damageTypes.Add(Rust.DamageType.Heat, 5f);
				hitInfo.DoHitEffects = true;
				hitInfo.DidHit = true;
				hitInfo.HitBone = 0U;
				hitInfo.Initiator = this;
				hitInfo.PointStart = base.transform.position;
				global::Effect.server.Run("assets/bundled/prefabs/fx/impacts/additive/fire.prefab", info.Initiator, 0U, new Vector3(0f, 1f, 0f), Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
				basePlayer.ShowToast(global::GameTip.Styles.Red_Normal, global::HelicopterDebris.TooHotToHarvestPhrase, false, Array.Empty<string>());
				return;
			}
		}
		else
		{
			if (this.resourceDispenser)
			{
				this.resourceDispenser.OnResourceDispenserAttacked(info);
			}
			base.OnAttacked(info);
		}
	}

	// Token: 0x0400373A RID: 14138
	public global::ItemDefinition metalFragments;

	// Token: 0x0400373B RID: 14139
	public global::ItemDefinition hqMetal;

	// Token: 0x0400373C RID: 14140
	public global::ItemDefinition charcoal;

	// Token: 0x0400373D RID: 14141
	[Tooltip("Divide mass by this amount to produce a scalar of resources, default = 5")]
	public float massReductionScalar = 5f;

	// Token: 0x0400373E RID: 14142
	private global::ResourceDispenser resourceDispenser;

	// Token: 0x0400373F RID: 14143
	public float tooHotUntil;

	// Token: 0x04003740 RID: 14144
	private static Translate.Phrase TooHotToHarvestPhrase = new Translate.Phrase("debris_too_hot", "The debris is too hot to harvest! Wait for it to cool off");
}
