using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Ai.Gen2;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020000E5 RID: 229
public class BaseMelee : global::AttackEntity
{
	// Token: 0x06001363 RID: 4963 RVA: 0x0006A0B0 File Offset: 0x000682B0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseMelee.OnRpcMessage", 0))
		{
			if (rpc == 2215098782U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - CLEntityThrow ");
				}
				using (TimeWarning.New("CLEntityThrow", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2215098782U, "CLEntityThrow", this, player, false))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(2215098782U, "CLEntityThrow", this, player))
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
							this.CLEntityThrow(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in CLEntityThrow", true);
					}
				}
				return true;
			}
			if (rpc == 3168282921U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - CLProject ");
				}
				using (TimeWarning.New("CLProject", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3168282921U, "CLProject", this, player, false))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3168282921U, "CLProject", this, player))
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
							this.CLProject(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in CLProject", true);
					}
				}
				return true;
			}
			if (rpc == 4088326849U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - PlayerAttack ");
				}
				using (TimeWarning.New("PlayerAttack", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(4088326849U, "PlayerAttack", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.PlayerAttack(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in PlayerAttack", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x0006A558 File Offset: 0x00068758
	public override void GetAttackStats(global::HitInfo info)
	{
		List<Rust.DamageTypeEntry> entries = this.damageTypes;
		if (this.deployableDamageOverrides != null && this.deployableDamageOverrides.Count > 0 && info.HitEntity is global::DecayEntity && !(info.HitEntity is global::BuildingBlock) && !(info.HitEntity is global::BasePlayer) && !(info.HitEntity is global::Door) && !(info.HitEntity is global::SimpleBuildingBlock) && !(info.HitEntity is global::LootContainer))
		{
			entries = this.deployableDamageOverrides;
		}
		info.damageTypes.Add(entries);
		info.CanGather = this.gathering.Any();
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x0006A5F4 File Offset: 0x000687F4
	public virtual void DoAttackShared(global::HitInfo info)
	{
		if (Interface.CallHook("OnPlayerAttack", this.GetOwnerPlayer(), info) != null)
		{
			return;
		}
		this.GetAttackStats(info);
		if (info.HitEntity != null)
		{
			using (TimeWarning.New("OnAttacked", 50))
			{
				info.HitEntity.OnAttacked(info);
			}
		}
		if (info.DoHitEffects && base.isServer)
		{
			using (TimeWarning.New("ImpactEffect", 20))
			{
				global::Effect.server.ImpactEffect(info, null);
			}
			if (!base.IsDestroyed)
			{
				SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnMeleeHit(this, info);
			}
		}
		if (base.isServer && !base.IsDestroyed)
		{
			using (TimeWarning.New("UpdateItemCondition", 50))
			{
				this.UpdateItemCondition(info);
			}
			base.StartAttackCooldown(this.repeatDelay);
		}
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x0006A6F8 File Offset: 0x000688F8
	public global::ResourceDispenser.GatherPropertyEntry GetGatherInfoFromIndex(global::ResourceDispenser.GatherType index)
	{
		return this.gathering.GetFromIndex(index);
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x0006A708 File Offset: 0x00068908
	public virtual bool CanHit(global::HitTest info)
	{
		return true;
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x0006A70C File Offset: 0x0006890C
	public float TotalDamage()
	{
		float num = 0f;
		foreach (Rust.DamageTypeEntry damageTypeEntry in this.damageTypes)
		{
			if (damageTypeEntry.amount > 0f)
			{
				num += damageTypeEntry.amount;
			}
		}
		return num;
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x0006A778 File Offset: 0x00068978
	public bool IsItemBroken()
	{
		global::Item ownerItem = base.GetOwnerItem();
		return ownerItem == null || ownerItem.isBroken;
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x0006A798 File Offset: 0x00068998
	public void LoseCondition(float amount)
	{
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		if (!base.UsingInfiniteAmmoCheat)
		{
			ownerItem.LoseCondition(amount);
		}
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x0006A7C0 File Offset: 0x000689C0
	public virtual float GetConditionLoss()
	{
		return 1f;
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x0006A7C8 File Offset: 0x000689C8
	public void UpdateItemCondition(global::HitInfo info)
	{
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null || !ownerItem.hasCondition)
		{
			return;
		}
		if (info != null && info.DidHit && !info.DidGather)
		{
			float num = this.GetConditionLoss();
			float num2 = 0f;
			foreach (Rust.DamageTypeEntry damageTypeEntry in this.damageTypes)
			{
				if (damageTypeEntry.amount > 0f)
				{
					num2 += Mathf.Clamp(damageTypeEntry.amount - info.damageTypes.Get(damageTypeEntry.type), 0f, damageTypeEntry.amount);
				}
			}
			num += num2 * 0.2f;
			if (!base.UsingInfiniteAmmoCheat)
			{
				ownerItem.LoseCondition(num);
			}
		}
	}

	// Token: 0x0600136D RID: 4973 RVA: 0x0006A8A8 File Offset: 0x00068AA8
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	public void PlayerAttack(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.VerifyClientAttack(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		using (TimeWarning.New("PlayerAttack", 50))
		{
			using (PlayerAttack playerAttack = msg.read.Proto<PlayerAttack>(null))
			{
				if (playerAttack != null)
				{
					global::HitInfo hitInfo = Facepunch.Pool.Get<global::HitInfo>();
					hitInfo.LoadFromAttack(playerAttack.attack, true);
					hitInfo.Initiator = player;
					hitInfo.Weapon = this;
					hitInfo.WeaponPrefab = this;
					hitInfo.Predicted = msg.connection;
					hitInfo.damageProperties = this.damageProperties;
					if (Interface.CallHook("OnMeleeAttack", player, hitInfo) != null)
					{
						return;
					}
					if (hitInfo.IsNaNOrInfinity())
					{
						string shortPrefabName = base.ShortPrefabName;
						global::AntiHack.Log(player, global::AntiHackType.MeleeHack, "Contains NaN (" + shortPrefabName + ")", true);
						player.stats.combat.LogInvalid(hitInfo, "melee_nan");
					}
					else
					{
						global::BaseEntity hitEntity = hitInfo.HitEntity;
						global::BasePlayer basePlayer = hitInfo.HitEntity as global::BasePlayer;
						bool flag = basePlayer != null;
						bool flag2 = flag && basePlayer.IsSleeping();
						bool flag3 = flag && basePlayer.IsWounded();
						bool flag4 = flag && basePlayer.isMounted;
						bool flag5 = flag && basePlayer.HasParent();
						bool flag6 = hitEntity != null;
						bool flag7 = flag6 && hitEntity.IsNpc;
						if (ConVar.AntiHack.melee_protection > 0)
						{
							bool flag8 = true;
							float num = 1f + ConVar.AntiHack.melee_forgiveness;
							float melee_clientframes = ConVar.AntiHack.melee_clientframes;
							float melee_serverframes = ConVar.AntiHack.melee_serverframes;
							float num2 = melee_clientframes / 60f;
							float num3 = melee_serverframes * Mathx.Max(UnityEngine.Time.deltaTime, UnityEngine.Time.smoothDeltaTime, UnityEngine.Time.fixedDeltaTime);
							float num4 = (player.desyncTimeClamped + num2 + num3) * num;
							int num5 = 1075904512;
							if (ConVar.AntiHack.melee_terraincheck)
							{
								num5 |= 8388608;
							}
							if (ConVar.AntiHack.melee_vehiclecheck)
							{
								num5 |= 134217728;
							}
							if (flag && hitInfo.boneArea == (global::HitArea)-1)
							{
								string shortPrefabName2 = base.ShortPrefabName;
								string shortPrefabName3 = basePlayer.ShortPrefabName;
								global::AntiHack.Log(player, global::AntiHackType.MeleeHack, string.Concat(new string[]
								{
									"Bone is invalid  (",
									shortPrefabName2,
									" on ",
									shortPrefabName3,
									" bone ",
									hitInfo.HitBone.ToString(),
									")"
								}), true);
								player.stats.combat.LogInvalid(hitInfo, "melee_bone");
								flag8 = false;
							}
							if (ConVar.AntiHack.melee_protection >= 2)
							{
								if (flag6)
								{
									float num6 = hitEntity.AntiHackVelocity() + hitEntity.GetParentVelocity().magnitude;
									float num7 = hitEntity.AntiHackPadding() + num4 * num6;
									float num8 = hitEntity.Distance(hitInfo.HitPositionWorld);
									if (num8 > num7)
									{
										string shortPrefabName4 = base.ShortPrefabName;
										string shortPrefabName5 = hitEntity.ShortPrefabName;
										global::AntiHack.Log(player, global::AntiHackType.MeleeHack, string.Concat(new string[]
										{
											"Entity too far away (",
											shortPrefabName4,
											" on ",
											shortPrefabName5,
											" with ",
											num8.ToString(),
											"m > ",
											num7.ToString(),
											"m in ",
											num4.ToString(),
											"s)"
										}), true);
										player.stats.combat.LogInvalid(hitInfo, "melee_target");
										flag8 = false;
									}
								}
								if (ConVar.AntiHack.melee_protection >= 4 && flag8 && flag && !flag7 && !flag2 && !flag3 && !flag4 && !flag5)
								{
									float magnitude = basePlayer.GetParentVelocity().magnitude;
									float num9 = basePlayer.AntiHackPadding() + num4 * magnitude + ConVar.AntiHack.tickhistoryforgiveness;
									float num10 = basePlayer.tickHistory.Distance(basePlayer, hitInfo.HitPositionWorld);
									if (num10 > num9)
									{
										string shortPrefabName6 = base.ShortPrefabName;
										string shortPrefabName7 = basePlayer.ShortPrefabName;
										global::AntiHack.Log(player, global::AntiHackType.MeleeHack, string.Concat(new string[]
										{
											"Player too far away (",
											shortPrefabName6,
											" on ",
											shortPrefabName7,
											" with ",
											num10.ToString(),
											"m > ",
											num9.ToString(),
											"m in ",
											num4.ToString(),
											"s)"
										}), true);
										player.stats.combat.LogInvalid(hitInfo, "player_distance");
										flag8 = false;
									}
								}
							}
							if (ConVar.AntiHack.melee_protection >= 1)
							{
								if (ConVar.AntiHack.melee_protection >= 4)
								{
									float magnitude2 = player.GetParentVelocity().magnitude;
									float num11 = player.AntiHackPadding() + num4 * magnitude2 + num * this.maxDistance;
									float num12 = player.tickHistory.Distance(player, hitInfo.HitPositionWorld);
									if (num12 > num11)
									{
										string shortPrefabName8 = base.ShortPrefabName;
										string text = flag6 ? hitEntity.ShortPrefabName : "world";
										global::AntiHack.Log(player, global::AntiHackType.MeleeHack, string.Concat(new string[]
										{
											"Initiator too far away (tick history) (",
											shortPrefabName8,
											" on ",
											text,
											" with ",
											num12.ToString(),
											"m > ",
											num11.ToString(),
											"m in ",
											num4.ToString(),
											"s)"
										}), true);
										player.stats.combat.LogInvalid(hitInfo, "melee_initiator_tick");
										flag8 = false;
									}
								}
								else
								{
									float num13 = player.AntiHackVelocity() + player.GetParentVelocity().magnitude;
									float num14 = player.AntiHackPadding() + num4 * num13 + num * this.maxDistance;
									float num15 = player.Distance(hitInfo.HitPositionWorld);
									if (num15 > num14)
									{
										string shortPrefabName9 = base.ShortPrefabName;
										string text2 = flag6 ? hitEntity.ShortPrefabName : "world";
										global::AntiHack.Log(player, global::AntiHackType.MeleeHack, string.Concat(new string[]
										{
											"Initiator too far away (",
											shortPrefabName9,
											" on ",
											text2,
											" with ",
											num15.ToString(),
											"m > ",
											num14.ToString(),
											"m in ",
											num4.ToString(),
											"s)"
										}), true);
										player.stats.combat.LogInvalid(hitInfo, "melee_initiator");
										flag8 = false;
									}
								}
							}
							if (ConVar.AntiHack.melee_protection >= 3)
							{
								if (flag6)
								{
									Vector3 center = player.eyes.center;
									Vector3 position = player.eyes.position;
									Vector3 pointStart = hitInfo.PointStart;
									Vector3 vector = hitInfo.HitPositionWorld;
									vector -= (vector - pointStart).normalized * 0.001f;
									Vector3 vector2 = hitInfo.PositionOnRay(vector);
									Vector3 b = Vector3.zero;
									Vector3 b2 = Vector3.zero;
									Vector3 b3 = Vector3.zero;
									if (ConVar.AntiHack.melee_backtracking > 0f)
									{
										b = (position - center).normalized * ConVar.AntiHack.melee_backtracking;
										b2 = (pointStart - position).normalized * ConVar.AntiHack.melee_backtracking;
										b3 = (vector2 - pointStart).normalized * ConVar.AntiHack.melee_backtracking;
									}
									bool flag9 = global::GamePhysics.LineOfSight(center - b, position + b, num5, null) && global::GamePhysics.LineOfSight(position - b2, pointStart + b2, num5, null) && global::GamePhysics.LineOfSight(pointStart - b3, vector2, num5, null) && global::GamePhysics.LineOfSight(vector2, vector, num5, null) && global::GamePhysics.LineOfSight(position, vector, num5, null);
									if (!flag9)
									{
										player.stats.Add("hit_" + hitEntity.Categorize() + "_indirect_los", 1, global::Stats.Server);
									}
									else
									{
										player.stats.Add("hit_" + hitEntity.Categorize() + "_direct_los", 1, global::Stats.Server);
									}
									if (!flag9)
									{
										string shortPrefabName10 = base.ShortPrefabName;
										string shortPrefabName11 = hitEntity.ShortPrefabName;
										global::BasePlayer ply = player;
										global::AntiHackType type = global::AntiHackType.MeleeHack;
										string[] array = new string[14];
										array[0] = "Line of sight entity (";
										array[1] = shortPrefabName10;
										array[2] = " on ";
										array[3] = shortPrefabName11;
										array[4] = ") ";
										int num16 = 5;
										Vector3 vector3 = center;
										array[num16] = vector3.ToString();
										array[6] = " ";
										int num17 = 7;
										vector3 = position;
										array[num17] = vector3.ToString();
										array[8] = " ";
										int num18 = 9;
										vector3 = pointStart;
										array[num18] = vector3.ToString();
										array[10] = " ";
										int num19 = 11;
										vector3 = vector2;
										array[num19] = vector3.ToString();
										array[12] = " ";
										int num20 = 13;
										vector3 = vector;
										array[num20] = vector3.ToString();
										global::AntiHack.Log(ply, type, string.Concat(array), true);
										player.stats.combat.LogInvalid(hitInfo, "melee_los_entity");
										flag8 = false;
									}
								}
								if (flag8 && flag && !flag7)
								{
									Vector3 hitPositionWorld = hitInfo.HitPositionWorld;
									Vector3 position2 = basePlayer.eyes.position;
									Vector3 vector4 = basePlayer.CenterPoint();
									float melee_losforgiveness = ConVar.AntiHack.melee_losforgiveness;
									bool flag10 = global::GamePhysics.LineOfSight(hitPositionWorld, position2, num5, 0f, melee_losforgiveness, null) && global::GamePhysics.LineOfSight(position2, hitPositionWorld, num5, melee_losforgiveness, 0f, null);
									if (!flag10)
									{
										flag10 = (global::GamePhysics.LineOfSight(hitPositionWorld, vector4, num5, 0f, melee_losforgiveness, null) && global::GamePhysics.LineOfSight(vector4, hitPositionWorld, num5, melee_losforgiveness, 0f, null));
									}
									if (!flag10)
									{
										string shortPrefabName12 = base.ShortPrefabName;
										string shortPrefabName13 = basePlayer.ShortPrefabName;
										global::BasePlayer ply2 = player;
										global::AntiHackType type2 = global::AntiHackType.MeleeHack;
										string[] array2 = new string[12];
										array2[0] = "Line of sight player (";
										array2[1] = shortPrefabName12;
										array2[2] = " on ";
										array2[3] = shortPrefabName13;
										array2[4] = ") ";
										int num21 = 5;
										Vector3 vector3 = hitPositionWorld;
										array2[num21] = vector3.ToString();
										array2[6] = " ";
										int num22 = 7;
										vector3 = position2;
										array2[num22] = vector3.ToString();
										array2[8] = " or ";
										int num23 = 9;
										vector3 = hitPositionWorld;
										array2[num23] = vector3.ToString();
										array2[10] = " ";
										int num24 = 11;
										vector3 = vector4;
										array2[num24] = vector3.ToString();
										global::AntiHack.Log(ply2, type2, string.Concat(array2), true);
										player.stats.combat.LogInvalid(hitInfo, "melee_los_player");
										flag8 = false;
									}
								}
							}
							if (!flag8)
							{
								global::AntiHack.AddViolation(player, global::AntiHackType.MeleeHack, ConVar.AntiHack.melee_penalty, null);
								return;
							}
						}
						player.metabolism.UseHeart(this.heartStress * 0.2f);
						using (TimeWarning.New("DoAttackShared", 50))
						{
							this.DoAttackShared(hitInfo);
						}
						Facepunch.Pool.Free<global::HitInfo>(ref hitInfo);
					}
				}
			}
		}
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x0006B398 File Offset: 0x00069598
	public override bool CanBeUsedInWater()
	{
		return true;
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x0006B39C File Offset: 0x0006959C
	public virtual string GetStrikeEffectPath(string materialName)
	{
		for (int i = 0; i < this.materialStrikeFX.Count; i++)
		{
			if (this.materialStrikeFX[i].materialName == materialName && this.materialStrikeFX[i].fx.isValid)
			{
				return this.materialStrikeFX[i].fx.resourcePath;
			}
		}
		return this.strikeFX.resourcePath;
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x0006B414 File Offset: 0x00069614
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		if (base.isClient)
		{
			return;
		}
		if (base.HasAttackCooldown())
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		base.StartAttackCooldown(this.repeatDelay * 2f);
		ownerPlayer.SignalBroadcast(global::BaseEntity.Signal.Attack, string.Empty, null);
		if (this.swingEffect.isValid)
		{
			global::Effect.server.Run(this.swingEffect.resourcePath, base.transform.position, Vector3.forward, ownerPlayer.net.connection, false, null, 0, global::Effect.Type.Generic);
		}
		if (base.IsInvoking(new Action(this.ServerUse_Strike)))
		{
			base.CancelInvoke(new Action(this.ServerUse_Strike));
		}
		base.Invoke(new Action(this.ServerUse_Strike), this.aiStrikeDelay);
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x0006B4E0 File Offset: 0x000696E0
	public virtual void ServerUse_OnHit(global::HitInfo info)
	{
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x0006B4E4 File Offset: 0x000696E4
	public void ServerUse_Strike()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		Vector3 position = ownerPlayer.eyes.position;
		Vector3 vector = ownerPlayer.eyes.BodyForward();
		for (int i = 0; i < 2; i++)
		{
			List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
			global::GamePhysics.TraceAll(new Ray(position - vector * ((i == 0) ? 0f : 0.2f), vector), (i == 0) ? 0f : this.attackRadius, list, this.effectiveRange + 0.2f, 1220225809, QueryTriggerInteraction.UseGlobal, null);
			bool flag = false;
			for (int j = 0; j < list.Count; j++)
			{
				RaycastHit hit = list[j];
				global::BaseEntity entity = hit.GetEntity();
				if (!(entity == null) && (!(entity != null) || (!(entity == ownerPlayer) && !entity.EqualNetID(ownerPlayer))) && (!(entity != null) || !entity.isClient) && !(entity.Categorize() == ownerPlayer.Categorize()))
				{
					float num = 0f;
					foreach (Rust.DamageTypeEntry damageTypeEntry in this.damageTypes)
					{
						num += damageTypeEntry.amount;
					}
					entity.OnAttacked(new global::HitInfo(ownerPlayer, entity, Rust.DamageType.Slash, num * this.npcDamageScale));
					global::HitInfo hitInfo = Facepunch.Pool.Get<global::HitInfo>();
					hitInfo.HitEntity = entity;
					hitInfo.HitPositionWorld = hit.point;
					hitInfo.HitNormalWorld = -vector;
					if (entity is global::BaseNpc || entity is global::BasePlayer)
					{
						hitInfo.HitMaterial = global::StringPool.Get("Flesh");
					}
					else
					{
						hitInfo.HitMaterial = global::StringPool.Get((hit.GetCollider().sharedMaterial != null) ? hit.GetCollider().sharedMaterial.GetName() : "generic");
					}
					this.ServerUse_OnHit(hitInfo);
					global::Effect.server.ImpactEffect(hitInfo, null);
					Facepunch.Pool.Free<global::HitInfo>(ref hitInfo);
					flag = true;
					if (!(entity != null) || entity.ShouldBlockProjectiles())
					{
						break;
					}
				}
			}
			Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
			if (flag)
			{
				break;
			}
		}
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x0006B740 File Offset: 0x00069940
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.baseMelee = Facepunch.Pool.Get<ProtoBuf.BaseMelee>();
			info.msg.baseMelee.canThrowAsProjectile = this.canThrowAsProjectile;
			info.msg.baseMelee.onlyThrowAsProjectile = this.onlyThrowAsProjectile;
		}
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x0006B798 File Offset: 0x00069998
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06001375 RID: 4981 RVA: 0x0006B7A4 File Offset: 0x000699A4
	public bool canThrowCheck
	{
		get
		{
			return this.canThrowAsProjectile || this.canThrowAsEntity;
		}
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x0006B7B8 File Offset: 0x000699B8
	public override Vector3 GetInheritedVelocity(global::BasePlayer player, Vector3 direction)
	{
		return player.GetInheritedThrowVelocity(direction);
	}

	// Token: 0x06001377 RID: 4983 RVA: 0x0006B7C4 File Offset: 0x000699C4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void CLEntityThrow(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.VerifyClientAttack(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (player == null)
		{
			return;
		}
		if (player.IsHeadUnderwater())
		{
			return;
		}
		if (!this.canThrowAsEntity)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Not throwable (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "not_throwable");
			return;
		}
		global::Item item = this.GetItem();
		if (item == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Item not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "item_missing");
			return;
		}
		global::ItemModEntityThrow component = item.info.GetComponent<global::ItemModEntityThrow>();
		if (component == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Item mod not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "mod_missing");
			return;
		}
		Vector3 vector = msg.read.Vector3();
		Vector3 normalized = msg.read.Vector3().normalized;
		if (msg.player.isMounted || msg.player.HasParent())
		{
			vector = msg.player.eyes.position;
		}
		else if (!base.ValidateEyePos(msg.player, vector, true))
		{
			return;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(component.entityPrefab.resourcePath, vector, Quaternion.LookRotation(normalized), true);
		if (baseEntity == null)
		{
			return;
		}
		baseEntity.SetCreatorEntity(player);
		baseEntity.skinID = this.skinID;
		baseEntity.OwnerID = player.userID;
		baseEntity.SetVelocity(this.GetInheritedVelocity(msg.player, normalized) + normalized * component.throwVelocity + msg.player.estimatedVelocity * 0.5f);
		baseEntity.Spawn();
		if (component.consumeOnThrow)
		{
			if (this.ThrowFullStack)
			{
				item.SetParent(null);
			}
			else
			{
				item.UseItem(1);
				if (item.amount == 0)
				{
					item.SetParent(null);
				}
			}
		}
		SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnWeaponThrown(player, this, this.canAiHearIt);
		this.OnEntityThrow(baseEntity);
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x0006BA08 File Offset: 0x00069C08
	protected virtual void OnEntityThrow(global::BaseEntity ent)
	{
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x0006BA0C File Offset: 0x00069C0C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void CLProject(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.VerifyClientAttack(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (player == null)
		{
			return;
		}
		if (player.IsHeadUnderwater())
		{
			return;
		}
		if (!this.canThrowAsProjectile)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Not throwable (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "not_throwable");
			return;
		}
		global::Item item = this.GetItem();
		if (item == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Item not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "item_missing");
			return;
		}
		global::ItemModProjectile component = item.info.GetComponent<global::ItemModProjectile>();
		if (component == null)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Item mod not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "mod_missing");
			return;
		}
		using (ProjectileShoot projectileShoot = msg.read.Proto<ProjectileShoot>(null))
		{
			if (projectileShoot.projectiles.Count != 1)
			{
				global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Projectile count mismatch (" + base.ShortPrefabName + ")", true);
				player.stats.combat.LogInvalid(player, this, "count_mismatch");
			}
			else
			{
				player.CleanupExpiredProjectiles();
				Guid projectileGroupId = Guid.NewGuid();
				foreach (ProjectileShoot.Projectile projectile in projectileShoot.projectiles)
				{
					if (player.HasFiredProjectile(projectile.projectileID))
					{
						global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Duplicate ID (" + projectile.projectileID.ToString() + ")", true);
						player.stats.combat.LogInvalid(player, this, "duplicate_id");
					}
					else
					{
						Vector3 positionOffset = Vector3.zero;
						if (ConVar.AntiHack.projectile_positionoffset && (player.isMounted || player.HasParent()))
						{
							if (!base.ValidateEyePos(player, projectile.startPos, false))
							{
								continue;
							}
							Vector3 position = player.eyes.position;
							positionOffset = position - projectile.startPos;
							projectile.startPos = position;
						}
						else if (!base.ValidateEyePos(player, projectile.startPos, true))
						{
							continue;
						}
						global::Item pickupItem = this.ThrowFullStack ? item : global::ItemManager.CreateByItemID(item.info.itemid, 1, 0UL);
						player.NoteFiredProjectile(projectile.projectileID, projectile.startPos, projectile.startVel, this, item.info, projectileGroupId, positionOffset, pickupItem);
						global::Effect effect = new global::Effect();
						effect.Init(global::Effect.Type.Projectile, projectile.startPos, projectile.startVel, msg.connection);
						effect.scale = 1f;
						effect.pooledString = component.GetOverrideProjectile(this).resourcePath;
						effect.number = projectile.seed;
						global::EffectNetwork.Send(effect);
					}
				}
				if (this.ThrowFullStack)
				{
					item.SetParent(null);
				}
				else
				{
					item.UseItem(1);
					if (item.amount == 0)
					{
						item.SetParent(null);
					}
				}
				Interface.CallHook("OnMeleeThrown", player, item);
				SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnWeaponThrown(player, this, this.canAiHearIt);
			}
		}
	}

	// Token: 0x040005FC RID: 1532
	[Header("Melee")]
	public global::DamageProperties damageProperties;

	// Token: 0x040005FD RID: 1533
	public List<Rust.DamageTypeEntry> damageTypes;

	// Token: 0x040005FE RID: 1534
	public List<Rust.DamageTypeEntry> deployableDamageOverrides;

	// Token: 0x040005FF RID: 1535
	public float maxDistance = 1.5f;

	// Token: 0x04000600 RID: 1536
	public float attackRadius = 0.3f;

	// Token: 0x04000601 RID: 1537
	public bool isAutomatic = true;

	// Token: 0x04000602 RID: 1538
	public bool blockSprintOnAttack = true;

	// Token: 0x04000603 RID: 1539
	public bool canUntieCrates;

	// Token: 0x04000604 RID: 1540
	public bool longResourceForgiveness;

	// Token: 0x04000605 RID: 1541
	[Header("Effects")]
	public global::GameObjectRef strikeFX;

	// Token: 0x04000606 RID: 1542
	public bool useStandardHitEffects = true;

	// Token: 0x04000607 RID: 1543
	[Header("NPCUsage")]
	public float aiStrikeDelay = 0.2f;

	// Token: 0x04000608 RID: 1544
	public global::GameObjectRef swingEffect;

	// Token: 0x04000609 RID: 1545
	public List<global::BaseMelee.MaterialFX> materialStrikeFX = new List<global::BaseMelee.MaterialFX>();

	// Token: 0x0400060A RID: 1546
	[Header("Other")]
	[Range(0f, 1f)]
	public float heartStress = 0.5f;

	// Token: 0x0400060B RID: 1547
	public global::ResourceDispenser.GatherProperties gathering;

	// Token: 0x0400060C RID: 1548
	[Header("Throwing")]
	public bool canThrowAsProjectile;

	// Token: 0x0400060D RID: 1549
	public bool canThrowAsEntity;

	// Token: 0x0400060E RID: 1550
	public bool canAiHearIt;

	// Token: 0x0400060F RID: 1551
	public bool canScareAiWhenAimed;

	// Token: 0x04000610 RID: 1552
	public bool onlyThrowAsProjectile;

	// Token: 0x04000611 RID: 1553
	public bool ThrowFullStack = true;

	// Token: 0x020000E6 RID: 230
	[Serializable]
	public class MaterialFX
	{
		// Token: 0x04000612 RID: 1554
		public string materialName;

		// Token: 0x04000613 RID: 1555
		public global::GameObjectRef fx;
	}
}
