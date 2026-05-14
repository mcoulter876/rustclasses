using System;
using ConVar;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x020007B1 RID: 1969
public class AttackEntity : global::HeldEntity
{
	// Token: 0x060045FF RID: 17919 RVA: 0x0019EA38 File Offset: 0x0019CC38
	public virtual Vector3 GetInheritedVelocity(global::BasePlayer player, Vector3 direction)
	{
		return Vector3.zero;
	}

	// Token: 0x06004600 RID: 17920 RVA: 0x0019EA40 File Offset: 0x0019CC40
	public virtual float AmmoFraction()
	{
		return 0f;
	}

	// Token: 0x06004601 RID: 17921 RVA: 0x0019EA48 File Offset: 0x0019CC48
	public virtual bool CanReload()
	{
		return false;
	}

	// Token: 0x06004602 RID: 17922 RVA: 0x0019EA4C File Offset: 0x0019CC4C
	public virtual bool ServerIsReloading()
	{
		return false;
	}

	// Token: 0x06004603 RID: 17923 RVA: 0x0019EA50 File Offset: 0x0019CC50
	public virtual void ServerReload()
	{
	}

	// Token: 0x06004604 RID: 17924 RVA: 0x0019EA54 File Offset: 0x0019CC54
	public virtual bool ServerTryReload(global::IAmmoContainer ammoSource)
	{
		return true;
	}

	// Token: 0x06004605 RID: 17925 RVA: 0x0019EA58 File Offset: 0x0019CC58
	public virtual void TopUpAmmo()
	{
	}

	// Token: 0x06004606 RID: 17926 RVA: 0x0019EA5C File Offset: 0x0019CC5C
	public virtual Vector3 ModifyAIAim(Vector3 eulerInput, float swayModifier = 1f)
	{
		return eulerInput;
	}

	// Token: 0x17000531 RID: 1329
	// (get) Token: 0x06004607 RID: 17927 RVA: 0x0019EA60 File Offset: 0x0019CC60
	public float NextAttackTime
	{
		get
		{
			return this.nextAttackTime;
		}
	}

	// Token: 0x06004608 RID: 17928 RVA: 0x0019EA70 File Offset: 0x0019CC70
	public virtual void GetAttackStats(global::HitInfo info)
	{
	}

	// Token: 0x06004609 RID: 17929 RVA: 0x0019EA74 File Offset: 0x0019CC74
	public void StartAttackCooldownRaw(float cooldown)
	{
		this.nextAttackTime = UnityEngine.Time.time + cooldown;
	}

	// Token: 0x0600460A RID: 17930 RVA: 0x0019EA88 File Offset: 0x0019CC88
	public void StartAttackCooldown(float cooldown)
	{
		this.nextAttackTime = this.CalculateCooldownTime(this.nextAttackTime, cooldown, true, false);
	}

	// Token: 0x0600460B RID: 17931 RVA: 0x0019EAAC File Offset: 0x0019CCAC
	public void ResetAttackCooldown()
	{
		this.nextAttackTime = float.NegativeInfinity;
	}

	// Token: 0x0600460C RID: 17932 RVA: 0x0019EAC0 File Offset: 0x0019CCC0
	public bool HasAttackCooldown()
	{
		return UnityEngine.Time.time < this.nextAttackTime;
	}

	// Token: 0x0600460D RID: 17933 RVA: 0x0019EAD4 File Offset: 0x0019CCD4
	protected float GetAttackCooldown()
	{
		return Mathf.Max(this.nextAttackTime - UnityEngine.Time.time, 0f);
	}

	// Token: 0x0600460E RID: 17934 RVA: 0x0019EAF4 File Offset: 0x0019CCF4
	protected float GetAttackIdle()
	{
		return Mathf.Max(UnityEngine.Time.time - this.nextAttackTime, 0f);
	}

	// Token: 0x0600460F RID: 17935 RVA: 0x0019EB14 File Offset: 0x0019CD14
	protected float CalculateCooldownTime(float nextTime, float cooldown, bool catchup, bool unscaledTime)
	{
		float num = unscaledTime ? UnityEngine.Time.unscaledTime : UnityEngine.Time.time;
		float num2 = 0f;
		if (base.isServer)
		{
			global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
			num2 += 0.1f;
			num2 += cooldown * 0.1f;
			num2 += (ownerPlayer ? ownerPlayer.desyncTimeClamped : 0.1f);
			num2 += Mathf.Max(UnityEngine.Time.deltaTime, UnityEngine.Time.smoothDeltaTime);
		}
		if (nextTime < 0f)
		{
			nextTime = Mathf.Max(0f, num + cooldown - num2);
		}
		else if (num - nextTime <= num2)
		{
			nextTime = Mathf.Min(nextTime + cooldown, num + cooldown);
		}
		else
		{
			nextTime = Mathf.Max(nextTime + cooldown, num + cooldown - num2);
		}
		return nextTime;
	}

	// Token: 0x06004610 RID: 17936 RVA: 0x0019EBC4 File Offset: 0x0019CDC4
	public virtual int GetImpactEffectNumberValue(global::HitInfo info)
	{
		return 0;
	}

	// Token: 0x06004611 RID: 17937 RVA: 0x0019EBC8 File Offset: 0x0019CDC8
	public virtual global::Effect.Type GetEffectType(global::HitInfo info)
	{
		return global::Effect.Type.Generic;
	}

	// Token: 0x06004612 RID: 17938 RVA: 0x0019EBCC File Offset: 0x0019CDCC
	public virtual Rust.DamageType GetDamageTypeForEffect(global::HitInfo info)
	{
		return info.damageTypes.GetMajorityDamageType();
	}

	// Token: 0x06004613 RID: 17939 RVA: 0x0019EBDC File Offset: 0x0019CDDC
	protected bool VerifyClientRPC(global::BasePlayer player)
	{
		if (player == null)
		{
			Debug.LogWarning("Received RPC from null player");
			return false;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Owner not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "owner_missing");
			return false;
		}
		if (ownerPlayer != player)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Player mismatch (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "player_mismatch");
			return false;
		}
		if (player.IsDead())
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Player dead (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "player_dead");
			return false;
		}
		if (player.IsWounded())
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Player down (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "player_down");
			return false;
		}
		if (player.IsSleeping())
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Player sleeping (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "player_sleeping");
			return false;
		}
		if (player.desyncTimeRaw > ConVar.AntiHack.maxdesync)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, string.Concat(new string[]
			{
				"Player stalled (",
				base.ShortPrefabName,
				" with ",
				player.desyncTimeRaw.ToString(),
				"s)"
			}), true);
			player.stats.combat.LogInvalid(player, this, "player_stalled");
			return false;
		}
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Item not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "item_missing");
			return false;
		}
		if (ownerItem.isBroken)
		{
			global::AntiHack.Log(player, global::AntiHackType.AttackHack, "Item broken (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "item_broken");
			return false;
		}
		return true;
	}

	// Token: 0x06004614 RID: 17940 RVA: 0x0019EE28 File Offset: 0x0019D028
	protected virtual bool VerifyClientAttack(global::BasePlayer player)
	{
		if (!this.VerifyClientRPC(player))
		{
			return false;
		}
		if (this.HasAttackCooldown())
		{
			global::AntiHack.Log(player, global::AntiHackType.CooldownHack, string.Concat(new string[]
			{
				"T-",
				this.GetAttackCooldown().ToString(),
				"s (",
				base.ShortPrefabName,
				")"
			}), true);
			player.stats.combat.LogInvalid(player, this, "attack_cooldown");
			return false;
		}
		return true;
	}

	// Token: 0x06004615 RID: 17941 RVA: 0x0019EEA8 File Offset: 0x0019D0A8
	protected bool ValidateEyePos(global::BasePlayer player, Vector3 eyePos, bool checkLineOfSight = true)
	{
		object obj = Interface.CallHook("OnEyePosValidate", this, player, eyePos, checkLineOfSight);
		if (obj is bool)
		{
			return (bool)obj;
		}
		bool flag = true;
		if (eyePos.IsNaNOrInfinity())
		{
			string shortPrefabName = base.ShortPrefabName;
			global::AntiHack.Log(player, global::AntiHackType.EyeHack, "Contains NaN (" + shortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "eye_nan");
			flag = false;
		}
		if (ConVar.AntiHack.eye_protection > 0)
		{
			if (ConVar.AntiHack.eye_protection >= 1)
			{
				float num = player.GetParentVelocity().magnitude + player.GetMountVelocity().magnitude;
				float num2 = (((player.HasParent() || player.isMounted) ? ConVar.AntiHack.eye_distance_parented_mounted_forgiveness : 0f) + player.estimatedSpeed > 0f) ? ConVar.AntiHack.eye_forgiveness : 0f;
				float num3 = num + num2;
				float num4 = player.tickHistory.Distance(player, eyePos);
				if (num4 > num3)
				{
					string shortPrefabName2 = base.ShortPrefabName;
					global::AntiHack.Log(player, global::AntiHackType.EyeHack, string.Concat(new string[]
					{
						"Distance (",
						shortPrefabName2,
						" on attack with ",
						num4.ToString(),
						"m > ",
						num3.ToString(),
						"m)"
					}), true);
					player.stats.combat.LogInvalid(player, this, "eye_distance");
					flag = false;
				}
			}
			if (ConVar.AntiHack.eye_protection >= 3)
			{
				float num5 = Mathf.Abs(player.GetMountVelocity().y + player.GetParentVelocity().y) + global::BasePlayer.GetJumpHeight();
				float num6 = Mathf.Abs(player.eyes.position.y - eyePos.y);
				if (num6 > num5)
				{
					string shortPrefabName3 = base.ShortPrefabName;
					global::AntiHack.Log(player, global::AntiHackType.EyeHack, string.Concat(new string[]
					{
						"Altitude (",
						shortPrefabName3,
						" on attack with ",
						num6.ToString(),
						"m > ",
						num5.ToString(),
						"m)"
					}), true);
					player.stats.combat.LogInvalid(player, this, "eye_altitude");
					flag = false;
				}
			}
			if (checkLineOfSight)
			{
				int num7 = 2162688;
				if (ConVar.AntiHack.eye_terraincheck)
				{
					num7 |= 8388608;
				}
				if (ConVar.AntiHack.eye_vehiclecheck)
				{
					num7 |= 134217728;
				}
				if (ConVar.AntiHack.eye_protection >= 2)
				{
					Vector3 center = player.eyes.center;
					Vector3 position = player.eyes.position;
					if (!global::GamePhysics.LineOfSightRadius(center, position, num7, ConVar.AntiHack.eye_losradius, null) || !global::GamePhysics.LineOfSightRadius(position, eyePos, num7, ConVar.AntiHack.eye_losradius, null))
					{
						string shortPrefabName4 = base.ShortPrefabName;
						global::AntiHackType type = global::AntiHackType.EyeHack;
						string[] array = new string[8];
						array[0] = "Line of sight (";
						array[1] = shortPrefabName4;
						array[2] = " on attack) ";
						int num8 = 3;
						Vector3 vector = center;
						array[num8] = vector.ToString();
						array[4] = " ";
						int num9 = 5;
						vector = position;
						array[num9] = vector.ToString();
						array[6] = " ";
						int num10 = 7;
						vector = eyePos;
						array[num10] = vector.ToString();
						global::AntiHack.Log(player, type, string.Concat(array), true);
						player.stats.combat.LogInvalid(player, this, "eye_los");
						flag = false;
					}
				}
				if (ConVar.AntiHack.eye_protection >= 4 && !player.HasParent())
				{
					Vector3 position2 = player.eyes.position;
					float num11 = Vector3.Distance(position2, eyePos);
					Collider collider;
					if (num11 > ConVar.AntiHack.eye_noclip_cutoff)
					{
						if (global::AntiHack.TestNoClipping(player, position2, eyePos, global::BasePlayer.NoClipRadius(ConVar.AntiHack.eye_noclip_margin), ConVar.AntiHack.eye_noclip_backtracking, out collider, false, null, true, false))
						{
							string shortPrefabName5 = base.ShortPrefabName;
							global::AntiHackType type2 = global::AntiHackType.EyeHack;
							string[] array2 = new string[6];
							array2[0] = "NoClip (cutoff) (";
							array2[1] = shortPrefabName5;
							array2[2] = " on attack) ";
							int num12 = 3;
							Vector3 vector = position2;
							array2[num12] = vector.ToString();
							array2[4] = " ";
							int num13 = 5;
							vector = eyePos;
							array2[num13] = vector.ToString();
							global::AntiHack.Log(player, type2, string.Concat(array2), true);
							player.stats.combat.LogInvalid(player, this, "eye_noclip_cutoff");
							flag = false;
						}
					}
					else if (num11 > 0.01f && global::AntiHack.TestNoClipping(player, position2, eyePos, 0.1f, ConVar.AntiHack.eye_noclip_backtracking, out collider, false, null, true, false))
					{
						string shortPrefabName6 = base.ShortPrefabName;
						global::AntiHackType type3 = global::AntiHackType.EyeHack;
						string[] array3 = new string[6];
						array3[0] = "NoClip (";
						array3[1] = shortPrefabName6;
						array3[2] = " on attack) ";
						int num14 = 3;
						Vector3 vector = position2;
						array3[num14] = vector.ToString();
						array3[4] = " ";
						int num15 = 5;
						vector = eyePos;
						array3[num15] = vector.ToString();
						global::AntiHack.Log(player, type3, string.Concat(array3), true);
						player.stats.combat.LogInvalid(player, this, "eye_noclip");
						flag = false;
					}
				}
			}
			if (!flag)
			{
				global::AntiHack.AddViolation(player, global::AntiHackType.EyeHack, ConVar.AntiHack.eye_penalty, null);
			}
			else if (ConVar.AntiHack.eye_protection >= 5 && !player.HasParent() && !player.isMounted)
			{
				player.eyeHistory.PushBack(eyePos);
			}
		}
		return flag;
	}

	// Token: 0x06004616 RID: 17942 RVA: 0x0019F3A4 File Offset: 0x0019D5A4
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		this.StartAttackCooldown(this.deployDelay * 0.9f);
	}

	// Token: 0x040032FF RID: 13055
	[Header("Attack Entity")]
	public float deployDelay = 1f;

	// Token: 0x04003300 RID: 13056
	public float repeatDelay = 0.5f;

	// Token: 0x04003301 RID: 13057
	public float animationDelay;

	// Token: 0x04003302 RID: 13058
	[Header("NPCUsage")]
	public float effectiveRange = 1f;

	// Token: 0x04003303 RID: 13059
	public float npcDamageScale = 1f;

	// Token: 0x04003304 RID: 13060
	public float attackLengthMin = -1f;

	// Token: 0x04003305 RID: 13061
	public float attackLengthMax = -1f;

	// Token: 0x04003306 RID: 13062
	public float attackSpacing;

	// Token: 0x04003307 RID: 13063
	public float aiAimSwayOffset;

	// Token: 0x04003308 RID: 13064
	public float aiAimCone;

	// Token: 0x04003309 RID: 13065
	public bool aiOnlyInRange;

	// Token: 0x0400330A RID: 13066
	public float CloseRangeAddition;

	// Token: 0x0400330B RID: 13067
	public float MediumRangeAddition;

	// Token: 0x0400330C RID: 13068
	public float LongRangeAddition;

	// Token: 0x0400330D RID: 13069
	public bool CanUseAtMediumRange = true;

	// Token: 0x0400330E RID: 13070
	public bool CanUseAtLongRange = true;

	// Token: 0x0400330F RID: 13071
	public global::SoundDefinition[] reloadSounds;

	// Token: 0x04003310 RID: 13072
	public global::SoundDefinition thirdPersonMeleeSound;

	// Token: 0x04003311 RID: 13073
	[Header("Recoil Compensation")]
	public float recoilCompDelayOverride;

	// Token: 0x04003312 RID: 13074
	public bool wantsRecoilComp;

	// Token: 0x04003313 RID: 13075
	public bool showCrosshairOnTutorial;

	// Token: 0x04003314 RID: 13076
	public bool noHeadshots;

	// Token: 0x04003315 RID: 13077
	public global::EncryptedValue<float> nextAttackTime = float.NegativeInfinity;
}
