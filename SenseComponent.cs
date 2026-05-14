using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Events;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001904 RID: 6404
	public class SenseComponent : global::EntityComponent<global::BaseEntity>
	{
		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06009343 RID: 37699 RVA: 0x003461FC File Offset: 0x003443FC
		public float RefreshInterval
		{
			get
			{
				if (!this.ShouldRefreshFast)
				{
					return SenseComponent.maxRefreshIntervalSeconds;
				}
				return SenseComponent.minRefreshIntervalSeconds;
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06009344 RID: 37700 RVA: 0x00346214 File Offset: 0x00344414
		// (set) Token: 0x06009345 RID: 37701 RVA: 0x00346250 File Offset: 0x00344450
		private double LastTickTime
		{
			get
			{
				double num = this._lastTickTime.GetValueOrDefault();
				if (this._lastTickTime == null)
				{
					num = UnityEngine.Time.timeAsDouble;
					this._lastTickTime = new double?(num);
					return num;
				}
				return num;
			}
			set
			{
				this._lastTickTime = new double?(value);
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06009346 RID: 37702 RVA: 0x00346260 File Offset: 0x00344460
		// (set) Token: 0x06009347 RID: 37703 RVA: 0x00346268 File Offset: 0x00344468
		public bool HasPlayerInVicinity { get; private set; }

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06009348 RID: 37704 RVA: 0x00346274 File Offset: 0x00344474
		public bool ShouldRefreshFast
		{
			get
			{
				return this.HasPlayerInVicinity || (this.Target != null && this.Target.IsNonNpcPlayer());
			}
		}

		// Token: 0x06009349 RID: 37705 RVA: 0x0034629C File Offset: 0x0034449C
		public void GetPerceivedAllies(List<global::BaseEntity> allies)
		{
			using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
			{
				foreach (KeyValuePair<global::BaseEntity, double> keyValuePair in this._alliesWeAreAwareOf)
				{
					global::BaseEntity baseEntity;
					double num;
					keyValuePair.Deconstruct(out baseEntity, out num);
					global::BaseEntity baseEntity2 = baseEntity;
					global::BaseCombatEntity baseCombatEntity;
					if (!baseEntity2.IsValid() || (baseEntity2.Is(out baseCombatEntity) && baseCombatEntity.IsDead()))
					{
						pooledList.Add(baseEntity2);
					}
					else
					{
						allies.Add(baseEntity2);
					}
				}
				foreach (global::BaseEntity key in pooledList)
				{
					this._alliesWeAreAwareOf.Remove(key);
				}
			}
		}

		// Token: 0x0600934A RID: 37706 RVA: 0x00346384 File Offset: 0x00344584
		public void GetInitialAllies(List<global::BaseEntity> allies)
		{
			using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
			{
				foreach (KeyValuePair<global::BaseEntity, double> keyValuePair in this._alliesWeAreAwareOf)
				{
					global::BaseEntity baseEntity;
					double num;
					keyValuePair.Deconstruct(out baseEntity, out num);
					global::BaseEntity baseEntity2 = baseEntity;
					double num2 = num;
					global::BaseCombatEntity baseCombatEntity;
					if (!baseEntity2.IsValid() || (baseEntity2.Is(out baseCombatEntity) && baseCombatEntity.IsDead()))
					{
						pooledList.Add(baseEntity2);
					}
					else if (num2 - this.spawnTime <= (double)(SenseComponent.maxRefreshIntervalSeconds * 2f))
					{
						allies.Add(baseEntity2);
					}
				}
				foreach (global::BaseEntity key in pooledList)
				{
					this._alliesWeAreAwareOf.Remove(key);
				}
			}
		}

		// Token: 0x0600934B RID: 37707 RVA: 0x00346488 File Offset: 0x00344688
		public static Vector3 GetEntityLineOfSightTestPoint(global::BaseEntity entity, bool ignoreCrouch = true)
		{
			return SenseComponent.GetEntityLineOfSightTestPoint(entity, entity.transform.position, ignoreCrouch);
		}

		// Token: 0x0600934C RID: 37708 RVA: 0x0034649C File Offset: 0x0034469C
		public static Vector3 GetEntityLineOfSightTestPoint(global::BaseEntity entity, Vector3 entityPosition, bool ignoreCrouch = true)
		{
			global::BasePlayer basePlayer;
			if (!entity.ToNonNpcPlayer(out basePlayer))
			{
				return entityPosition + entity.bounds.size.y * Vector3.up;
			}
			if (ignoreCrouch)
			{
				return entityPosition + global::PlayerEyes.EyeOffset.y * Vector3.up;
			}
			return entityPosition + (basePlayer.eyes.position - basePlayer.transform.position);
		}

		// Token: 0x0600934D RID: 37709 RVA: 0x00346514 File Offset: 0x00344714
		public bool FindTargetLKP(out Vector3 lkp, bool applyHeightOffset = false, bool predict = false, bool ignoreCrouch = true)
		{
			global::BaseEntity entity;
			if (!this.FindTarget(out entity))
			{
				lkp = Vector3.zero;
				return false;
			}
			return this.FindLKP(entity, out lkp, applyHeightOffset, predict, ignoreCrouch);
		}

		// Token: 0x0600934E RID: 37710 RVA: 0x00346544 File Offset: 0x00344744
		public bool FindLKP(global::BaseEntity entity, out Vector3 lkp, bool applyHeightOffset = false, bool predict = false, bool ignoreCrouch = true)
		{
			SenseComponent.VisibilityStatus visibilityStatus;
			if (!this.GetVisibilityStatus(entity, out visibilityStatus))
			{
				lkp = Vector3.zero;
				return false;
			}
			if (visibilityStatus.IsVisible && visibilityStatus.IsAware)
			{
				lkp = entity.transform.position;
			}
			else
			{
				lkp = (predict ? visibilityStatus.predictedPosition : visibilityStatus.lastKnownPosition);
			}
			if (applyHeightOffset)
			{
				lkp = SenseComponent.GetEntityLineOfSightTestPoint(entity, lkp, ignoreCrouch);
			}
			return true;
		}

		// Token: 0x0600934F RID: 37711 RVA: 0x003465BC File Offset: 0x003447BC
		public bool GetVisibilityStatus(global::BaseEntity entity, out SenseComponent.VisibilityStatus status)
		{
			status = null;
			return this.CanTarget(entity) && this.entitiesWeAreAwareOf.TryGetValue(entity, out status);
		}

		// Token: 0x06009350 RID: 37712 RVA: 0x003465E0 File Offset: 0x003447E0
		public bool Forget(global::BaseEntity entity)
		{
			SenseComponent.VisibilityStatus visibilityStatus;
			if (!this.entitiesWeAreAwareOf.TryGetValue(entity, out visibilityStatus))
			{
				return false;
			}
			this.entitiesWeAreAwareOf.Remove(entity);
			Facepunch.Pool.Free<SenseComponent.VisibilityStatus>(ref visibilityStatus);
			return true;
		}

		// Token: 0x06009351 RID: 37713 RVA: 0x00346614 File Offset: 0x00344814
		public bool IsVisible(global::BaseEntity entity)
		{
			SenseComponent.VisibilityStatus visibilityStatus;
			return this.GetVisibilityStatus(entity, out visibilityStatus) && visibilityStatus.IsVisible;
		}

		// Token: 0x06009352 RID: 37714 RVA: 0x00346634 File Offset: 0x00344834
		public void GetSeenEntities(List<global::BaseEntity> perceivedEntities)
		{
			using (TimeWarning.New("SenseComponent:GetSeenEntities", 0))
			{
				foreach (global::BaseEntity baseEntity in this.entitiesWeAreAwareOf.Keys)
				{
					if (this.IsVisible(baseEntity))
					{
						perceivedEntities.Add(baseEntity);
					}
				}
			}
		}

		// Token: 0x06009353 RID: 37715 RVA: 0x003466B8 File Offset: 0x003448B8
		public void GetOncePerceivedEntities(List<global::BaseEntity> perceivedEntities)
		{
			foreach (global::BaseEntity baseEntity in this.entitiesWeAreAwareOf.Keys)
			{
				SenseComponent.VisibilityStatus visibilityStatus;
				if (this.GetVisibilityStatus(baseEntity, out visibilityStatus))
				{
					perceivedEntities.Add(baseEntity);
				}
			}
		}

		// Token: 0x06009354 RID: 37716 RVA: 0x0034671C File Offset: 0x0034491C
		public bool Trace(Vector3 source, Vector3 direction, out RaycastHit hitInfo, int layerMask, string debugCategory = "sight")
		{
			bool result;
			using (TimeWarning.New("Trace", 0))
			{
				result = global::GamePhysics.Trace(new Ray(source, direction), 0f, out hitInfo, direction.magnitude, layerMask, QueryTriggerInteraction.UseGlobal, null);
			}
			return result;
		}

		// Token: 0x06009355 RID: 37717 RVA: 0x00346770 File Offset: 0x00344970
		public bool IsLineOccluded(Vector3 a, Vector3 b, int layerMask, string debugCategory = "sight")
		{
			bool result;
			using (TimeWarning.New("IsLineOccluded", 0))
			{
				RaycastHit raycastHit;
				result = this.Trace(a, b - a, out raycastHit, layerMask, debugCategory);
			}
			return result;
		}

		// Token: 0x06009356 RID: 37718 RVA: 0x003467BC File Offset: 0x003449BC
		public bool CanSeeFromAt(Vector3 potentialLocation, Vector3 targetLocation, string debugCategory = "sight")
		{
			Vector3 b = Vector3.Cross((targetLocation - potentialLocation).NormalizeXZ(), Vector3.up) * 0.5f * 2f;
			return !this.IsLineOccluded(potentialLocation, targetLocation + b, 1218519041, debugCategory) || !this.IsLineOccluded(potentialLocation, targetLocation - b, 1218519041, debugCategory);
		}

		// Token: 0x06009357 RID: 37719 RVA: 0x00346824 File Offset: 0x00344A24
		public bool CanBeSeenAtFrom(Vector3 potentialLocation, Vector3 targetLocation, string debugCategory = "sight")
		{
			Vector3 b = Vector3.Cross((targetLocation - potentialLocation).NormalizeXZ(), Vector3.up) * 0.5f * 2f;
			return !this.IsLineOccluded(targetLocation, potentialLocation + b, 1218519041, debugCategory) || !this.IsLineOccluded(targetLocation, potentialLocation - b, 1218519041, debugCategory);
		}

		// Token: 0x06009358 RID: 37720 RVA: 0x0034688C File Offset: 0x00344A8C
		public override void InitShared()
		{
			base.InitShared();
			this.spawnTime = UnityEngine.Time.timeAsDouble;
		}

		// Token: 0x06009359 RID: 37721 RVA: 0x003468A0 File Offset: 0x00344AA0
		public override void Hurt(global::HitInfo hitInfo)
		{
			using (TimeWarning.New("SenseComponent:Hurt", 0))
			{
				global::BaseEntity initiator = hitInfo.Initiator;
				if (this.CanTarget(initiator))
				{
					Vector3 entityPositionGuess = initiator.transform.position + Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), Vector3.up) * Vector3.forward * 5f;
					this.SimulateSighting(initiator, entityPositionGuess);
					if (this.Target == null)
					{
						this.TrySetTarget(initiator, false);
					}
					else if (this.Target != initiator && !this.SwitchedTargetToFocusAggressorRecently && Vector3.Distance(base.baseEntity.transform.position, initiator.transform.position) < 50f && this.TrySetTarget(initiator, true))
					{
						this.lastTimeSwitchedTargetToFocusAggressor = new double?(UnityEngine.Time.timeAsDouble);
					}
				}
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x0600935A RID: 37722 RVA: 0x003469A0 File Offset: 0x00344BA0
		private bool IsInCombat
		{
			get
			{
				return base.baseEntity.HasFlag(global::BaseEntity.Flags.Reserved3);
			}
		}

		// Token: 0x0600935B RID: 37723 RVA: 0x003469B4 File Offset: 0x00344BB4
		public void SimulateSighting(global::BaseEntity entity, Vector3 entityPositionGuess)
		{
			SenseComponent.VisibilityStatus visibilityStatus;
			if (this.entitiesWeAreAwareOf.TryGetValue(entity, out visibilityStatus))
			{
				if (!visibilityStatus.IsVisible || !visibilityStatus.IsAware)
				{
					visibilityStatus.UpdateVisibility(false, 0.01f, 0f, new Vector3?(entityPositionGuess), new float?(1f));
					return;
				}
			}
			else
			{
				SenseComponent.VisibilityStatus fromPool = SenseComponent.VisibilityStatus.GetFromPool(base.baseEntity, entity, false, 0.01f, 0f, new Vector3?(entityPositionGuess), new float?(1f));
				this.entitiesWeAreAwareOf.Add(entity, fromPool);
			}
		}

		// Token: 0x0600935C RID: 37724 RVA: 0x00346A38 File Offset: 0x00344C38
		public void Tick()
		{
			using (TimeWarning.New("SenseComponent:Tick", 0))
			{
				double timeAsDouble = UnityEngine.Time.timeAsDouble;
				if (timeAsDouble >= this.nextRefreshTime)
				{
					float deltaTime = (float)(timeAsDouble - this.LastTickTime);
					this.LastTickTime = timeAsDouble;
					this.HasPlayerInVicinity = false;
					SenseComponent.entitiesUpdatedThisFrame.Clear();
					using (TimeWarning.New("SenseComponent:Tick:ProcessEntities", 0))
					{
						using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
						{
							float num;
							float num2;
							float num3;
							Vector3 vector;
							this.GetModifiedSenses(null, out num, out num2, out num3, out vector);
							global::BaseEntity.Query.Server.GetPlayersAndBrainsInSphere(base.baseEntity.transform.position, vector.z, pooledList, global::BaseEntity.Query.DistanceCheckType.None);
							foreach (global::BaseEntity baseEntity in pooledList)
							{
								if (!(baseEntity == base.baseEntity))
								{
									if (baseEntity.IsNonNpcPlayer())
									{
										this.HasPlayerInVicinity = true;
									}
									if (this.InSameTeam(baseEntity) && !this._alliesWeAreAwareOf.ContainsKey(baseEntity))
									{
										this._alliesWeAreAwareOf.Add(baseEntity, timeAsDouble);
									}
									if (this.CanTarget(baseEntity))
									{
										this.UpdateEntityVisibility(baseEntity, deltaTime);
									}
								}
							}
						}
					}
					using (TimeWarning.New("SenseComponent:Tick:RemoveEntities", 0))
					{
						using (PooledList<global::BaseEntity> pooledList2 = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
						{
							foreach (KeyValuePair<global::BaseEntity, SenseComponent.VisibilityStatus> keyValuePair in this.entitiesWeAreAwareOf)
							{
								global::BaseEntity baseEntity2;
								SenseComponent.VisibilityStatus visibilityStatus;
								keyValuePair.Deconstruct(out baseEntity2, out visibilityStatus);
								global::BaseEntity baseEntity3 = baseEntity2;
								SenseComponent.VisibilityStatus visibilityStatus2 = visibilityStatus;
								if (!this.CanTarget(baseEntity3))
								{
									pooledList2.Add(baseEntity3);
								}
								else if (!visibilityStatus2.IsVisible && visibilityStatus2.timeNotVisible > this.timeToForgetSightings.Value)
								{
									pooledList2.Add(baseEntity3);
								}
								else if (!SenseComponent.entitiesUpdatedThisFrame.Contains(baseEntity3))
								{
									if (this.IsInCombat)
									{
										this.UpdateEntityVisibility(baseEntity3, deltaTime);
									}
									else if (visibilityStatus2.IsVisible)
									{
										this.entitiesWeAreAwareOf[baseEntity3].UpdateVisibility(false, deltaTime, 0f, null, null);
									}
								}
							}
							SenseComponent.entitiesUpdatedThisFrame.Clear();
							foreach (global::BaseEntity baseEntity4 in pooledList2)
							{
								if (this.Target.IsValid() && this.Target == baseEntity4)
								{
									this.ClearTarget(false);
								}
								this.Forget(baseEntity4);
							}
						}
					}
					this.TickHearing(deltaTime);
					this.TickFoodDetection(deltaTime);
					this.TickFireDetection(deltaTime);
					this.TickTargeting(deltaTime);
					this.nextRefreshTime = UnityEngine.Time.timeAsDouble + (double)this.RefreshInterval;
				}
			}
		}

		// Token: 0x0600935D RID: 37725 RVA: 0x00346DD8 File Offset: 0x00344FD8
		private void GetModifiedSenses(global::BaseEntity entity, out float modTouchDistance, out float modHalfAngle, out float modShortVisionRange, out Vector3 modLongVisionRectangle)
		{
			modTouchDistance = this.touchDistance;
			modHalfAngle = this.ShortRangeVisionCone.halfAngle;
			modShortVisionRange = this.ShortRangeVisionCone.range;
			modLongVisionRectangle = this.LongRangeVisionRectangle;
			global::BasePlayer basePlayer;
			if (entity != null && entity.ToNonNpcPlayer(out basePlayer))
			{
				global::BaseVehicle baseVehicle;
				if (basePlayer.GetMountedVehicle().Is(out baseVehicle))
				{
					switch (baseVehicle.npcVisibilityCategory)
					{
					case global::BaseVehicle.NpcVisibilityCategory.LikeNormalPlayer:
						break;
					case global::BaseVehicle.NpcVisibilityCategory.QuiteObious:
						modTouchDistance = this.touchDistance * 6f;
						modShortVisionRange = this.LongRangeVisionRectangle.z;
						return;
					case global::BaseVehicle.NpcVisibilityCategory.VeryObvious:
						modTouchDistance = this.LongRangeVisionRectangle.z;
						modShortVisionRange = this.LongRangeVisionRectangle.z;
						return;
					default:
						if (ConVar.AI.logIssues)
						{
							Debug.LogError(string.Format("SenseComponent:GetModifiedSenses: Unknown npcVisibilityCategory {0} for vehicle {1}", baseVehicle.npcVisibilityCategory, baseVehicle));
							return;
						}
						break;
					}
				}
				else
				{
					if (basePlayer.IsDucked())
					{
						modTouchDistance = base.baseEntity.bounds.extents.z * 1.5f;
						modHalfAngle = this.ShortRangeVisionCone.halfAngle * 0.85f;
						modShortVisionRange = this.ShortRangeVisionCone.range * 0.5f;
						modLongVisionRectangle = Vector3.Scale(this.LongRangeVisionRectangle, new Vector3(3f, 0.5f, 0.5f));
						return;
					}
					if (basePlayer.IsRunning())
					{
						modTouchDistance = this.touchDistance * 3f;
						modShortVisionRange = this.ShortRangeVisionCone.range * 1.3f;
						modLongVisionRectangle = this.LongRangeVisionRectangle * 1.15f;
					}
				}
			}
		}

		// Token: 0x0600935E RID: 37726 RVA: 0x00346F6C File Offset: 0x0034516C
		private bool IsInAnyRange(global::BaseEntity entity, out float clarity)
		{
			bool result;
			using (TimeWarning.New("IsInAnyRange", 0))
			{
				Vector3 position = this.GetEyeTransform().GetPosition();
				Vector3 vector = this.GetEyeTransform().rotation * Vector3.forward;
				Vector3 vector2 = SenseComponent.GetEntityLineOfSightTestPoint(entity, false) - position;
				float magnitude = vector2.magnitude;
				float num;
				float num2;
				float num3;
				Vector3 vector3;
				this.GetModifiedSenses(entity, out num, out num2, out num3, out vector3);
				clarity = 0f;
				float num4 = Vector3.Angle(vector, vector2.normalized);
				if (magnitude < 1.2f)
				{
					clarity = 1f;
				}
				else if (num4 < num2)
				{
					if (magnitude < num3)
					{
						float num5 = Mathx.RemapValClamped(num4, num2, 0f, 0f, 1f);
						float num6 = Mathx.RemapValClamped(magnitude, num3, this.touchDistance, 0f, 1f);
						clarity = (num5 + num6) * 0.5f;
					}
					else
					{
						clarity = Mathx.RemapValClamped(magnitude, vector3.z, num3, 0f, 0.5f);
					}
				}
				else if (magnitude < num)
				{
					clarity = 1f;
					global::BasePlayer basePlayer;
					if (entity.ToNonNpcPlayer(out basePlayer))
					{
						if (basePlayer.IsRunning())
						{
							clarity = 2f;
						}
						else if (basePlayer.IsDucked())
						{
							clarity = 0.5f;
						}
					}
				}
				if (magnitude < num)
				{
					result = true;
				}
				else
				{
					if (num4 < num2)
					{
						if (magnitude < num3)
						{
							return true;
						}
						if ((this.IsInCombat || (TOD_Sky.Instance.IsDay && magnitude < vector3.z)) && SenseComponent.DistToLineYZ(position, vector, entity.transform.position) < vector3.y * 0.5f && SenseComponent.DistToLineXZ(position, vector, entity.transform.position) < vector3.x * 0.5f)
						{
							return true;
						}
					}
					clarity = 0f;
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600935F RID: 37727 RVA: 0x00347160 File Offset: 0x00345360
		private static float DistToLine(Vector3 lineStart, Vector3 lineDir, Vector3 point)
		{
			return Vector3.Cross(lineDir.normalized, point - lineStart).magnitude;
		}

		// Token: 0x06009360 RID: 37728 RVA: 0x00347188 File Offset: 0x00345388
		private static float DistToLineXZ(Vector3 lineStart, Vector3 lineDir, Vector3 point)
		{
			return SenseComponent.DistToLine(lineStart.WithY(0f), lineDir.WithY(0f), point.WithY(0f));
		}

		// Token: 0x06009361 RID: 37729 RVA: 0x003471B0 File Offset: 0x003453B0
		private static float DistToLineYZ(Vector3 lineStart, Vector3 lineDir, Vector3 point)
		{
			return SenseComponent.DistToLine(lineStart.WithX(0f), lineDir.WithX(0f), point.WithX(0f));
		}

		// Token: 0x06009362 RID: 37730 RVA: 0x003471D8 File Offset: 0x003453D8
		private void UpdateEntityVisibility(global::BaseEntity entity, float deltaTime)
		{
			float num;
			bool flag = this.IsInAnyRange(entity, out num);
			num *= 1f / ConVar.AI.npcReactionTime;
			num = Mathf.Max(num, 0.001f);
			global::BasePlayer entity2;
			if (flag && entity.ToNonNpcPlayer(out entity2))
			{
				Vector3 entityLineOfSightTestPoint = SenseComponent.GetEntityLineOfSightTestPoint(entity2, false);
				flag = !this.IsLineOccluded(this.EyePosition, entityLineOfSightTestPoint, 1218519041, "sight");
			}
			if (!flag)
			{
				num = 0f;
			}
			SenseComponent.VisibilityStatus visibilityStatus;
			if (this.entitiesWeAreAwareOf.TryGetValue(entity, out visibilityStatus))
			{
				visibilityStatus.UpdateVisibility(flag, deltaTime, num, null, null);
				SenseComponent.entitiesUpdatedThisFrame.Add(entity);
			}
			else if (flag)
			{
				SenseComponent.VisibilityStatus fromPool = SenseComponent.VisibilityStatus.GetFromPool(base.baseEntity, entity, true, deltaTime, num, null, null);
				this.entitiesWeAreAwareOf.Add(entity, fromPool);
				SenseComponent.entitiesUpdatedThisFrame.Add(entity);
			}
			SenseComponent.VisibilityStatus visibilityStatus2;
			Vector3 targetLKP;
			if (entity == this.Target && this.entitiesWeAreAwareOf.TryGetValue(entity, out visibilityStatus2) && this.FindLKP(entity, out targetLKP, true, false, visibilityStatus2.IsAware && visibilityStatus2.IsVisible))
			{
				this.TargetIsVisible = (visibilityStatus2.IsAware && visibilityStatus2.IsVisible);
				this.TargetLKP = targetLKP;
			}
		}

		// Token: 0x06009363 RID: 37731 RVA: 0x00347320 File Offset: 0x00345520
		public bool InSameTeam(global::BaseEntity other)
		{
			SenseComponent senseComponent;
			return (this.team != null && other.GetComponent<SenseComponent>().Is(out senseComponent) && this.team == senseComponent.team) || base.baseEntity.InSameNpcTeam(other);
		}

		// Token: 0x06009364 RID: 37732 RVA: 0x0034736C File Offset: 0x0034556C
		private void TickHearing(float deltaTime)
		{
			using (TimeWarning.New("SenseComponent:TickHearing", 0))
			{
				if (this.noiseRangeMultiplier > 0f)
				{
					using (PooledList<NpcNoiseEvent> pooledList = Facepunch.Pool.Get<PooledList<NpcNoiseEvent>>())
					{
						SingletonComponent<NpcNoiseManager>.Instance.GetNoisesAround(base.baseEntity.transform.position, this.hearingRange, pooledList);
						foreach (NpcNoiseEvent npcNoiseEvent in pooledList)
						{
							if (!this.noises.Contains(npcNoiseEvent) && !(npcNoiseEvent.Initiator == base.baseEntity) && this.CanTarget(npcNoiseEvent.Initiator) && UnityEngine.Time.timeAsDouble - npcNoiseEvent.EventTime <= 5.0)
							{
								float num;
								if (!SenseComponent.noiseRadii.TryGetValue(npcNoiseEvent.Intensity, out num))
								{
									Debug.LogError(string.Format("Unknown noise intensity: {0}", npcNoiseEvent.Intensity));
								}
								else if (Vector3.Distance(npcNoiseEvent.NoisePosition, base.baseEntity.transform.position) <= Mathf.Min(num * this.noiseRangeMultiplier, this.hearingRange))
								{
									this.noises.Add(npcNoiseEvent);
									this.SimulateSighting(npcNoiseEvent.Initiator, npcNoiseEvent.GuessedInitiatorPosition);
								}
							}
						}
					}
				}
				using (PooledList<NpcNoiseEvent> pooledList2 = Facepunch.Pool.Get<PooledList<NpcNoiseEvent>>())
				{
					foreach (NpcNoiseEvent npcNoiseEvent2 in this.noises)
					{
						if (!this.CanTarget(npcNoiseEvent2.Initiator) || UnityEngine.Time.timeAsDouble - npcNoiseEvent2.EventTime > 5.0)
						{
							pooledList2.Add(npcNoiseEvent2);
						}
					}
					foreach (NpcNoiseEvent item in pooledList2)
					{
						this.noises.Remove(item);
					}
				}
			}
		}

		// Token: 0x06009365 RID: 37733 RVA: 0x0034761C File Offset: 0x0034581C
		public bool FindMostRelevantNoise(out NpcNoiseEvent mostRelevantNoise)
		{
			bool result;
			using (TimeWarning.New("SenseComponent:FindMostRelevantPooledNoise", 0))
			{
				NpcNoiseEvent? npcNoiseEvent = null;
				foreach (NpcNoiseEvent npcNoiseEvent2 in this.noises)
				{
					if (this.CanTarget(npcNoiseEvent2.Initiator) && UnityEngine.Time.timeAsDouble - npcNoiseEvent2.EventTime <= 5.0 && (npcNoiseEvent == null || npcNoiseEvent2.Intensity > npcNoiseEvent.Value.Intensity))
					{
						npcNoiseEvent = new NpcNoiseEvent?(npcNoiseEvent2);
					}
				}
				if (npcNoiseEvent != null)
				{
					mostRelevantNoise = npcNoiseEvent.Value;
					result = true;
				}
				else
				{
					mostRelevantNoise = default(NpcNoiseEvent);
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06009366 RID: 37734 RVA: 0x00347704 File Offset: 0x00345904
		public void ForgetAllNoises()
		{
			this.noises.Clear();
		}

		// Token: 0x06009367 RID: 37735 RVA: 0x00347714 File Offset: 0x00345914
		public bool FindFood(out global::BaseEntity food)
		{
			if (!this._nearestFood.IsValid() || this._nearestFood.IsDestroyed || !SingletonComponent<global::NpcFoodManager>.Instance.Contains(this._nearestFood))
			{
				food = null;
				return false;
			}
			food = this._nearestFood;
			return true;
		}

		// Token: 0x06009368 RID: 37736 RVA: 0x00347750 File Offset: 0x00345950
		private void TickFoodDetection(float deltaTime)
		{
			using (TimeWarning.New("SenseComponent:TickFoodDetection", 0))
			{
				this._nearestFood = null;
				if (this.foodDetectionRange > 0f)
				{
					float num = this.foodDetectionRange * this.foodDetectionRange;
					float num2 = float.MaxValue;
					using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
					{
						SingletonComponent<global::NpcFoodManager>.Instance.GetFoodAround(base.baseEntity.transform.position, this.foodDetectionRange, pooledList);
						LimitedTurnNavAgent component = base.baseEntity.GetComponent<LimitedTurnNavAgent>();
						foreach (global::BaseEntity baseEntity in pooledList)
						{
							if (global::NpcFoodManager.IsFoodImmobile(baseEntity))
							{
								global::BaseCorpse baseCorpse = baseEntity as global::BaseCorpse;
								global::HeadDispenser headDispenser;
								global::BaseEntity entity;
								if (baseCorpse == null || !baseCorpse.GetComponent<global::HeadDispenser>().Is(out headDispenser) || !headDispenser.SourceEntity.GetEntity().Is(out entity) || !entity.InSameNpcTeam(base.baseEntity))
								{
									Vector3 vector;
									if (!component.IsPositionOnNavmesh(baseEntity.transform.position, out vector))
									{
										SingletonComponent<global::NpcFoodManager>.Instance.Remove(baseEntity);
									}
									else
									{
										vector = baseEntity.transform.position - base.baseEntity.transform.position;
										float sqrMagnitude = vector.sqrMagnitude;
										if (sqrMagnitude < num2 && sqrMagnitude < num)
										{
											this._nearestFood = baseEntity;
											num2 = sqrMagnitude;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06009369 RID: 37737 RVA: 0x00347910 File Offset: 0x00345B10
		public bool FindFire(out global::BaseEntity fire)
		{
			if (!this._nearestFire.IsValid() || this._nearestFire.IsDestroyed || !global::NpcFireManager.IsOnFire(this._nearestFire))
			{
				this._nearestFire = null;
			}
			fire = this._nearestFire;
			return fire != null;
		}

		// Token: 0x0600936A RID: 37738 RVA: 0x00347950 File Offset: 0x00345B50
		private void TickFireDetection(float deltaTime)
		{
			using (TimeWarning.New("SenseComponent:TickFireDetection", 0))
			{
				if (this.fireDetectionRange > 0f)
				{
					double num;
					if (this.Target != null && SingletonComponent<global::NpcFireManager>.Instance.DidMeleeWithFireRecently(base.baseEntity, this.Target, out num, 10f) && (this.lastMeleeTime == null || num != this.lastMeleeTime.Value))
					{
						this.lastMeleeTime = new double?(num);
						this.onFireMelee.Invoke();
					}
					using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
					{
						SingletonComponent<global::NpcFireManager>.Instance.GetFiresAround(base.baseEntity.transform.position, this.fireDetectionRange, pooledList);
						global::BaseEntity baseEntity = null;
						float num2 = this.fireDetectionRange * this.fireDetectionRange;
						float num3 = float.MaxValue;
						foreach (global::BaseEntity baseEntity2 in pooledList)
						{
							float sqrMagnitude = (baseEntity2.transform.position - base.baseEntity.transform.position).sqrMagnitude;
							if (sqrMagnitude < num3 && sqrMagnitude < num2)
							{
								baseEntity = baseEntity2;
								num3 = sqrMagnitude;
							}
						}
						if (baseEntity != null)
						{
							this._nearestFire = baseEntity;
						}
					}
				}
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x0600936B RID: 37739 RVA: 0x00347AF8 File Offset: 0x00345CF8
		private bool ChangedTargetRecently
		{
			get
			{
				return this.Target != null && this.lastTargetTime != null && UnityEngine.Time.timeAsDouble - this.lastTargetTime.Value < (double)this.TargetingCooldown;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x0600936C RID: 37740 RVA: 0x00347B34 File Offset: 0x00345D34
		private bool SwitchedTargetToFocusAggressorRecently
		{
			get
			{
				return this.Target != null && this.lastTimeSwitchedTargetToFocusAggressor != null && UnityEngine.Time.timeAsDouble - this.lastTimeSwitchedTargetToFocusAggressor.Value < (double)this.SwitchTargetToFocusAggressorCooldown;
			}
		}

		// Token: 0x0600936D RID: 37741 RVA: 0x00347B70 File Offset: 0x00345D70
		public LockState.LockHandle LockCurrentTarget()
		{
			return this.lockState.AddLock();
		}

		// Token: 0x0600936E RID: 37742 RVA: 0x00347B80 File Offset: 0x00345D80
		public bool UnlockTarget(ref LockState.LockHandle handle)
		{
			return this.lockState.RemoveLock(ref handle);
		}

		// Token: 0x0600936F RID: 37743 RVA: 0x00347B90 File Offset: 0x00345D90
		public bool CanTarget(global::BaseEntity entity)
		{
			if (!entity.IsValid())
			{
				return false;
			}
			if (entity.IsTransferProtected())
			{
				return false;
			}
			if (entity.IsDestroyed)
			{
				return false;
			}
			if (!entity.IsNonNpcPlayer() && !entity.IsNpc)
			{
				return false;
			}
			if (entity.IsNpcPlayer())
			{
				return false;
			}
			global::BaseCombatEntity baseCombatEntity = entity as global::BaseCombatEntity;
			if (baseCombatEntity != null && baseCombatEntity.IsDead())
			{
				return false;
			}
			if (this.InSameTeam(entity))
			{
				return false;
			}
			global::BasePlayer basePlayer = entity as global::BasePlayer;
			if (basePlayer != null)
			{
				if (ConVar.AI.ignoreplayers)
				{
					return false;
				}
				if (SimpleAIMemory.PlayerIgnoreList.Contains(basePlayer))
				{
					return false;
				}
			}
			object obj = Interface.CallHook("IOnNpcTarget", this, entity);
			return !(obj is bool) || (bool)obj;
		}

		// Token: 0x06009370 RID: 37744 RVA: 0x00347C38 File Offset: 0x00345E38
		public bool FindTarget(out global::BaseEntity target)
		{
			if (!this.CanTarget(this.Target))
			{
				this.ClearTarget(true);
				target = null;
				return false;
			}
			target = this.Target;
			return target != null;
		}

		// Token: 0x06009371 RID: 37745 RVA: 0x00347C64 File Offset: 0x00345E64
		public bool FindTargetPosition(out Vector3 targetPosition)
		{
			global::BaseEntity baseEntity;
			if (!this.FindTarget(out baseEntity))
			{
				targetPosition = Vector3.zero;
				return false;
			}
			targetPosition = baseEntity.transform.position;
			return true;
		}

		// Token: 0x06009372 RID: 37746 RVA: 0x00347C9C File Offset: 0x00345E9C
		public bool FindTargetStatus(out SenseComponent.VisibilityStatus status)
		{
			status = null;
			global::BaseEntity entity;
			return this.FindTarget(out entity) && this.GetVisibilityStatus(entity, out status);
		}

		// Token: 0x06009373 RID: 37747 RVA: 0x00347CC8 File Offset: 0x00345EC8
		public bool TrySetTarget(global::BaseEntity newTarget, bool bypassCooldown = true)
		{
			if (this.lockState.IsLocked)
			{
				return false;
			}
			if (newTarget == null)
			{
				this.ClearTarget(true);
				return true;
			}
			if (newTarget == this.Target)
			{
				return true;
			}
			if (!this.CanTarget(newTarget))
			{
				return false;
			}
			if (this.Target != null && !bypassCooldown && this.ChangedTargetRecently)
			{
				return false;
			}
			this.lastTargetTime = new double?(UnityEngine.Time.timeAsDouble);
			this.Target = newTarget;
			return true;
		}

		// Token: 0x06009374 RID: 37748 RVA: 0x00347D44 File Offset: 0x00345F44
		public void ClearTarget(bool forget = true)
		{
			if (!this.Target.IsValid())
			{
				return;
			}
			if (forget)
			{
				this.Forget(this.Target);
			}
			this.lastTargetTime = null;
			this.Target = null;
		}

		// Token: 0x06009375 RID: 37749 RVA: 0x00347D78 File Offset: 0x00345F78
		private void TickTargeting(float deltaTime)
		{
			using (TimeWarning.New("SenseComponent:TickTargeting", 0))
			{
				if (this.Target != null && !this.CanTarget(this.Target))
				{
					this.ClearTarget(true);
				}
				if (!(this.Target != null) || !this.SwitchedTargetToFocusAggressorRecently)
				{
					if (!(this.Target != null) || !this.ChangedTargetRecently)
					{
						using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
						{
							this.GetOncePerceivedEntities(pooledList);
							if (pooledList.Count != 0)
							{
								global::BaseEntity baseEntity = null;
								float num = float.NegativeInfinity;
								foreach (global::BaseEntity baseEntity2 in pooledList)
								{
									SenseComponent.VisibilityStatus visibilityStatus;
									Vector3 position;
									if (this.GetVisibilityStatus(baseEntity2, out visibilityStatus) && visibilityStatus.IsAware && this.FindLKP(baseEntity2, out position, false, true, true))
									{
										float num2 = 0f;
										float num3 = base.baseEntity.Distance(position);
										if (visibilityStatus.IsVisible && num3 < 3f)
										{
											num2 += 1000f;
										}
										num2 += Mathx.RemapValClamped(visibilityStatus.timeNotVisible, 0f, 10f, 1f, 0f) * 100f;
										num2 += Mathx.RemapValClamped(num3, 0f, 50f, 1f, 0f);
										if (num2 > num)
										{
											num = num2;
											baseEntity = baseEntity2;
										}
									}
								}
								if (baseEntity != null)
								{
									this.TrySetTarget(baseEntity, false);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06009376 RID: 37750 RVA: 0x00347F68 File Offset: 0x00346168
		// (set) Token: 0x06009377 RID: 37751 RVA: 0x00347F70 File Offset: 0x00346170
		public global::BaseEntity Target
		{
			get
			{
				return this._target;
			}
			private set
			{
				if (this._target == value)
				{
					return;
				}
				this._target = value;
				if (base.baseEntity.isServer)
				{
					base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06009378 RID: 37752 RVA: 0x00347FA4 File Offset: 0x003461A4
		// (set) Token: 0x06009379 RID: 37753 RVA: 0x00347FAC File Offset: 0x003461AC
		public Vector3 TargetLKP
		{
			get
			{
				return this._targetLkp;
			}
			private set
			{
				if (this._targetLkp == value)
				{
					return;
				}
				this._targetLkp = value;
				if (base.baseEntity.isServer)
				{
					base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x0600937A RID: 37754 RVA: 0x00347FE0 File Offset: 0x003461E0
		// (set) Token: 0x0600937B RID: 37755 RVA: 0x00347FE8 File Offset: 0x003461E8
		public bool TargetIsVisible
		{
			get
			{
				return this._targetIsVisible;
			}
			private set
			{
				if (value == this._targetIsVisible)
				{
					return;
				}
				this._targetIsVisible = value;
				if (base.baseEntity.isServer)
				{
					base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}

		// Token: 0x0600937C RID: 37756 RVA: 0x00348014 File Offset: 0x00346214
		public override void SaveComponent(global::BaseNetworkable.SaveInfo info)
		{
			base.SaveComponent(info);
			if (!base.baseEntity.isServer || info.forDisk)
			{
				return;
			}
			info.msg.npcTargetState = Facepunch.Pool.Get<NPCTargetState>();
			info.msg.npcTargetState.targetId = ((this.Target != null) ? this.Target.net.ID : default(NetworkableId));
			info.msg.npcTargetState.targetLkp = this._targetLkp;
			info.msg.npcTargetState.targetIsVisible = this._targetIsVisible;
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x0600937D RID: 37757 RVA: 0x003480B4 File Offset: 0x003462B4
		private global::NPCHumanoidAnimController ClientAnimController
		{
			get
			{
				global::NPCHumanoidAnimController result;
				if ((result = this._clientAnimController) == null)
				{
					result = (this._clientAnimController = base.baseEntity.GetComponentInChildren<global::NPCHumanoidAnimController>());
				}
				return result;
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x0600937E RID: 37758 RVA: 0x003480E0 File Offset: 0x003462E0
		public Vector3 EyePosition
		{
			get
			{
				Vector3 result;
				using (TimeWarning.New("SenseComponent:ClientEyePosition", 0))
				{
					if (this.ClientAnimController == null)
					{
						result = base.baseEntity.CenterPoint();
					}
					else
					{
						Vector3 vector = global::PlayerEyes.EyeOffset;
						if (this.ClientAnimController.IsCrouching)
						{
							vector += global::PlayerEyes.DuckOffset;
						}
						result = base.baseEntity.transform.position + vector;
					}
				}
				return result;
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x0600937F RID: 37759 RVA: 0x00348168 File Offset: 0x00346368
		private LimitedTurnNavAgent Agent
		{
			get
			{
				LimitedTurnNavAgent result;
				if ((result = this._agent) == null)
				{
					result = (this._agent = base.baseEntity.GetComponent<LimitedTurnNavAgent>());
				}
				return result;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06009380 RID: 37760 RVA: 0x00348194 File Offset: 0x00346394
		public Vector3 EyeOffset
		{
			get
			{
				return this.EyePosition - base.baseEntity.transform.position;
			}
		}

		// Token: 0x06009381 RID: 37761 RVA: 0x003481B4 File Offset: 0x003463B4
		private Matrix4x4 GetEyeTransform()
		{
			Matrix4x4 result;
			using (TimeWarning.New("SenseComponent:GetEyeTransform", 0))
			{
				Vector3 eyePosition = this.EyePosition;
				Quaternion quaternion = base.baseEntity.transform.rotation;
				if (this.Target != null && !this.Agent.IsSprinting && this.Agent.overrideDirection == null)
				{
					quaternion = Quaternion.LookRotation(this.TargetLKP - eyePosition, Vector3.up);
					quaternion = SenseComponent.Clamp(base.baseEntity.transform.rotation, quaternion, 90f);
				}
				result = Matrix4x4.TRS(eyePosition, quaternion, Vector3.one);
			}
			return result;
		}

		// Token: 0x06009382 RID: 37762 RVA: 0x00348274 File Offset: 0x00346474
		private static Quaternion Clamp(Quaternion originalForward, Quaternion targetRotation, float maxAngle)
		{
			float num = Quaternion.Angle(originalForward, targetRotation);
			if (num > maxAngle)
			{
				float t = maxAngle / num;
				return Quaternion.Slerp(originalForward, targetRotation, t);
			}
			return targetRotation;
		}

		// Token: 0x04008CD6 RID: 36054
		[SerializeField]
		private Vector3 LongRangeVisionRectangle = new Vector3(6f, 30f, 60f);

		// Token: 0x04008CD7 RID: 36055
		[SerializeField]
		private SenseComponent.Cone ShortRangeVisionCone = new SenseComponent.Cone(100f, 30f);

		// Token: 0x04008CD8 RID: 36056
		[SerializeField]
		private float touchDistance = 6f;

		// Token: 0x04008CD9 RID: 36057
		[SerializeField]
		private float noiseRangeMultiplier = 1f;

		// Token: 0x04008CDA RID: 36058
		[SerializeField]
		private float hearingRange = 50f;

		// Token: 0x04008CDB RID: 36059
		[SerializeField]
		private NPCTeam team;

		// Token: 0x04008CDC RID: 36060
		public global::ResettableFloat timeToForgetSightings = new global::ResettableFloat(30f);

		// Token: 0x04008CDD RID: 36061
		private const float timeToForgetNoises = 5f;

		// Token: 0x04008CDE RID: 36062
		private static HashSet<global::BaseEntity> entitiesUpdatedThisFrame = new HashSet<global::BaseEntity>();

		// Token: 0x04008CDF RID: 36063
		[ServerVar]
		public static float minRefreshIntervalSeconds = 0.2f;

		// Token: 0x04008CE0 RID: 36064
		[ServerVar]
		public static float maxRefreshIntervalSeconds = 1f;

		// Token: 0x04008CE1 RID: 36065
		private double? _lastTickTime;

		// Token: 0x04008CE2 RID: 36066
		private double nextRefreshTime;

		// Token: 0x04008CE4 RID: 36068
		private double spawnTime;

		// Token: 0x04008CE5 RID: 36069
		private Dictionary<global::BaseEntity, double> _alliesWeAreAwareOf = new Dictionary<global::BaseEntity, double>(3);

		// Token: 0x04008CE6 RID: 36070
		private Dictionary<global::BaseEntity, SenseComponent.VisibilityStatus> entitiesWeAreAwareOf = new Dictionary<global::BaseEntity, SenseComponent.VisibilityStatus>(8);

		// Token: 0x04008CE7 RID: 36071
		public static readonly Dictionary<NpcNoiseIntensity, float> noiseRadii = new Dictionary<NpcNoiseIntensity, float>
		{
			{
				NpcNoiseIntensity.None,
				0f
			},
			{
				NpcNoiseIntensity.Low,
				10f
			},
			{
				NpcNoiseIntensity.Medium,
				20f
			},
			{
				NpcNoiseIntensity.High,
				50f
			}
		};

		// Token: 0x04008CE8 RID: 36072
		private HashSet<NpcNoiseEvent> noises = new HashSet<NpcNoiseEvent>();

		// Token: 0x04008CE9 RID: 36073
		[SerializeField]
		private float foodDetectionRange = 30f;

		// Token: 0x04008CEA RID: 36074
		private global::BaseEntity _nearestFood;

		// Token: 0x04008CEB RID: 36075
		[SerializeField]
		private float fireDetectionRange = 20f;

		// Token: 0x04008CEC RID: 36076
		[NonSerialized]
		public UnityEvent onFireMelee = new UnityEvent();

		// Token: 0x04008CED RID: 36077
		private global::BaseEntity _nearestFire;

		// Token: 0x04008CEE RID: 36078
		private double? lastMeleeTime;

		// Token: 0x04008CEF RID: 36079
		[SerializeField]
		private float TargetingCooldown = 5f;

		// Token: 0x04008CF0 RID: 36080
		[SerializeField]
		private float SwitchTargetToFocusAggressorCooldown = 5f;

		// Token: 0x04008CF1 RID: 36081
		private LockState lockState = new LockState();

		// Token: 0x04008CF2 RID: 36082
		private double? lastTargetTime;

		// Token: 0x04008CF3 RID: 36083
		private double? lastTimeSwitchedTargetToFocusAggressor;

		// Token: 0x04008CF4 RID: 36084
		private global::BaseEntity _target;

		// Token: 0x04008CF5 RID: 36085
		private Vector3 _targetLkp;

		// Token: 0x04008CF6 RID: 36086
		private bool _targetIsVisible;

		// Token: 0x04008CF7 RID: 36087
		private global::NPCHumanoidAnimController _clientAnimController;

		// Token: 0x04008CF8 RID: 36088
		private LimitedTurnNavAgent _agent;

		// Token: 0x02001905 RID: 6405
		[Serializable]
		public struct Cone
		{
			// Token: 0x06009385 RID: 37765 RVA: 0x003483DC File Offset: 0x003465DC
			public Cone(float halfAngle = 80f, float range = 10f)
			{
				this.halfAngle = halfAngle;
				this.range = range;
			}

			// Token: 0x04008CF9 RID: 36089
			public float halfAngle;

			// Token: 0x04008CFA RID: 36090
			public float range;
		}

		// Token: 0x02001906 RID: 6406
		public class VisibilityStatus : Facepunch.Pool.IPooled
		{
			// Token: 0x17000E00 RID: 3584
			// (get) Token: 0x06009386 RID: 37766 RVA: 0x003483EC File Offset: 0x003465EC
			// (set) Token: 0x06009387 RID: 37767 RVA: 0x003483F4 File Offset: 0x003465F4
			public float clarity { get; private set; }

			// Token: 0x17000E01 RID: 3585
			// (get) Token: 0x06009388 RID: 37768 RVA: 0x00348400 File Offset: 0x00346600
			public bool IsAware
			{
				get
				{
					return this.clarity >= 1f;
				}
			}

			// Token: 0x17000E02 RID: 3586
			// (get) Token: 0x06009389 RID: 37769 RVA: 0x00348414 File Offset: 0x00346614
			public float Accuracy
			{
				get
				{
					if (!this.IsAware)
					{
						return 0f;
					}
					return Mathx.RemapValClamped(this.clarity, 1f, 2f, 0f, 1f);
				}
			}

			// Token: 0x17000E03 RID: 3587
			// (get) Token: 0x0600938A RID: 37770 RVA: 0x00348444 File Offset: 0x00346644
			// (set) Token: 0x0600938B RID: 37771 RVA: 0x0034844C File Offset: 0x0034664C
			public float timeVisible { get; private set; }

			// Token: 0x17000E04 RID: 3588
			// (get) Token: 0x0600938C RID: 37772 RVA: 0x00348458 File Offset: 0x00346658
			// (set) Token: 0x0600938D RID: 37773 RVA: 0x00348460 File Offset: 0x00346660
			public float timeNotVisible { get; private set; }

			// Token: 0x17000E05 RID: 3589
			// (get) Token: 0x0600938E RID: 37774 RVA: 0x0034846C File Offset: 0x0034666C
			public bool IsVisible
			{
				get
				{
					return this.timeVisible > 0f;
				}
			}

			// Token: 0x17000E06 RID: 3590
			// (get) Token: 0x0600938F RID: 37775 RVA: 0x0034847C File Offset: 0x0034667C
			// (set) Token: 0x06009390 RID: 37776 RVA: 0x00348484 File Offset: 0x00346684
			public float timeAwareAndVisible { get; private set; }

			// Token: 0x17000E07 RID: 3591
			// (get) Token: 0x06009391 RID: 37777 RVA: 0x00348490 File Offset: 0x00346690
			// (set) Token: 0x06009392 RID: 37778 RVA: 0x00348498 File Offset: 0x00346698
			public float timeNotAwareAndVisible { get; private set; }

			// Token: 0x17000E08 RID: 3592
			// (get) Token: 0x06009393 RID: 37779 RVA: 0x003484A4 File Offset: 0x003466A4
			// (set) Token: 0x06009394 RID: 37780 RVA: 0x003484AC File Offset: 0x003466AC
			public float timeWatched { get; private set; }

			// Token: 0x17000E09 RID: 3593
			// (get) Token: 0x06009395 RID: 37781 RVA: 0x003484B8 File Offset: 0x003466B8
			// (set) Token: 0x06009396 RID: 37782 RVA: 0x003484C0 File Offset: 0x003466C0
			public float timeNotWatched { get; private set; }

			// Token: 0x17000E0A RID: 3594
			// (get) Token: 0x06009397 RID: 37783 RVA: 0x003484CC File Offset: 0x003466CC
			// (set) Token: 0x06009398 RID: 37784 RVA: 0x003484D4 File Offset: 0x003466D4
			public float timeAimedAt { get; private set; }

			// Token: 0x17000E0B RID: 3595
			// (get) Token: 0x06009399 RID: 37785 RVA: 0x003484E0 File Offset: 0x003466E0
			// (set) Token: 0x0600939A RID: 37786 RVA: 0x003484E8 File Offset: 0x003466E8
			public float timeNotAimedAt { get; private set; }

			// Token: 0x17000E0C RID: 3596
			// (get) Token: 0x0600939B RID: 37787 RVA: 0x003484F4 File Offset: 0x003466F4
			// (set) Token: 0x0600939C RID: 37788 RVA: 0x003484FC File Offset: 0x003466FC
			public global::WaterLevel.WaterInfo? lastWaterInfo { get; private set; }

			// Token: 0x17000E0D RID: 3597
			// (get) Token: 0x0600939D RID: 37789 RVA: 0x00348508 File Offset: 0x00346708
			public bool isInWaterCached
			{
				get
				{
					global::BasePlayer basePlayer;
					if (!this.targetEntity.ToNonNpcPlayer(out basePlayer))
					{
						return false;
					}
					if (this.lastWaterInfo != null && this.lastTimeInWaterUpdated != null)
					{
						double? num = UnityEngine.Time.timeAsDouble - this.lastTimeInWaterUpdated;
						double num2 = (double)1f;
						if (!(num.GetValueOrDefault() > num2 & num != null))
						{
							goto IL_DE;
						}
					}
					global::BaseMountable baseMountable;
					Vector3 b = basePlayer.GetMounted().Is(out baseMountable) ? (Vector3.down * 0.5f) : Vector3.zero;
					this.lastWaterInfo = new global::WaterLevel.WaterInfo?(global::WaterLevel.GetWaterInfo(this.targetEntity.transform.position + b, false, false, null));
					this.lastTimeInWaterUpdated = new double?(UnityEngine.Time.timeAsDouble);
					IL_DE:
					return this.lastWaterInfo.Value.currentDepth >= 0.3f;
				}
			}

			// Token: 0x0600939E RID: 37790 RVA: 0x00348610 File Offset: 0x00346810
			public bool TryConsumeSurprise()
			{
				if (this.lastTimeSurprised == null)
				{
					return false;
				}
				this.lastTimeSurprised = null;
				return true;
			}

			// Token: 0x17000E0E RID: 3598
			// (get) Token: 0x0600939F RID: 37791 RVA: 0x00348630 File Offset: 0x00346830
			// (set) Token: 0x060093A0 RID: 37792 RVA: 0x00348638 File Offset: 0x00346838
			public bool IsCamping { get; private set; }

			// Token: 0x060093A1 RID: 37793 RVA: 0x00348644 File Offset: 0x00346844
			private void Reset()
			{
				this.isFirstAware = true;
				this.targetEntity = null;
				this.baseEntity = null;
				this.timeAwareAndVisible = 0f;
				this.timeNotAwareAndVisible = 100f;
				this.timeWatched = 0f;
				this.timeNotWatched = 100f;
				this.timeAimedAt = 0f;
				this.timeNotAimedAt = 100f;
				this.timeVisible = 0f;
				this.timeNotVisible = 100f;
				this.lastKnownPosition = Vector3.zero;
				this.predictedPosition = Vector3.zero;
				this.lastWaterInfo = null;
				this.lastTimeInWaterUpdated = null;
				this.lastTimeSurprised = null;
				this.IsCamping = false;
				this.clarity = 0f;
			}

			// Token: 0x060093A2 RID: 37794 RVA: 0x00348710 File Offset: 0x00346910
			public void EnterPool()
			{
				this.Reset();
			}

			// Token: 0x060093A3 RID: 37795 RVA: 0x00348718 File Offset: 0x00346918
			public void LeavePool()
			{
				this.Reset();
			}

			// Token: 0x060093A4 RID: 37796 RVA: 0x00348720 File Offset: 0x00346920
			public static SenseComponent.VisibilityStatus GetFromPool(global::BaseEntity baseEntity, global::BaseEntity targetEntity, bool isVisible, float deltaTime, float clarityGainSpeed, Vector3? lastKnownPositionOverride = null, float? minClarity = null)
			{
				SenseComponent.VisibilityStatus visibilityStatus = Facepunch.Pool.Get<SenseComponent.VisibilityStatus>();
				visibilityStatus.baseEntity = baseEntity;
				visibilityStatus.targetEntity = targetEntity;
				visibilityStatus.UpdateVisibility(isVisible, deltaTime, clarityGainSpeed, lastKnownPositionOverride, minClarity);
				return visibilityStatus;
			}

			// Token: 0x060093A5 RID: 37797 RVA: 0x00348744 File Offset: 0x00346944
			private bool CheckValid()
			{
				if (!this.baseEntity.IsValid() || !this.targetEntity.IsValid())
				{
					if (ConVar.AI.logIssues)
					{
						Debug.LogError(string.Format("SenseComponent:UpdateVisibility NRE: {0} {1}", this.baseEntity, this.targetEntity));
					}
					return false;
				}
				return true;
			}

			// Token: 0x060093A6 RID: 37798 RVA: 0x00348790 File Offset: 0x00346990
			public void UpdateVisibility(bool newVisibility, float deltaTime, float clarityGainSpeed, Vector3? lastKnownPositionOverride = null, float? minClarity = null)
			{
				if (!this.CheckValid())
				{
					return;
				}
				bool isAware = this.IsAware;
				Vector3 vector = this.lastKnownPosition;
				if (minClarity != null)
				{
					this.clarity = Mathf.Max(this.clarity, minClarity.Value);
				}
				else if (clarityGainSpeed > 0f)
				{
					this.clarity += clarityGainSpeed * (deltaTime / 1f);
				}
				else
				{
					this.clarity -= deltaTime / 3f;
				}
				this.clarity = Mathf.Clamp(this.clarity, 0f, 2f);
				bool flag = this.clarity >= 1f;
				if (lastKnownPositionOverride != null)
				{
					this.lastKnownPosition = lastKnownPositionOverride.Value;
					this.predictedPosition = lastKnownPositionOverride.Value;
				}
				else if (newVisibility && flag)
				{
					this.lastKnownPosition = this.targetEntity.transform.position;
					this.predictedPosition = this.targetEntity.transform.position;
				}
				if (this.timeNotAwareAndVisible < 1f)
				{
					this.predictedPosition = this.targetEntity.transform.position;
				}
				if (this.isFirstAware || (!isAware && flag && this.ShouldBeSurprised(vector)))
				{
					this.lastTimeSurprised = new double?(UnityEngine.Time.timeAsDouble);
				}
				if (this.lastTimeSurprised != null && UnityEngine.Time.timeAsDouble - this.lastTimeSurprised.Value > 3.0)
				{
					this.lastTimeSurprised = null;
				}
				if (!this.isFirstAware && !isAware && flag && this.timeNotVisible >= 2f && this.timeNotVisible < 15f)
				{
					float num = Vector3.Distance(vector, this.lastKnownPosition);
					this.IsCamping = (num < 6f);
				}
				if (newVisibility)
				{
					this.timeNotVisible = 0f;
					this.timeVisible += deltaTime;
				}
				else
				{
					this.timeVisible = 0f;
					this.timeNotVisible += deltaTime;
					this.timeAwareAndVisible = 0f;
					this.timeNotAwareAndVisible += deltaTime;
				}
				if (flag)
				{
					if (newVisibility)
					{
						this.timeNotAwareAndVisible = 0f;
						this.timeAwareAndVisible += deltaTime;
					}
					Vector3 lhs = this.targetEntity.transform.forward;
					Vector3 position = this.targetEntity.transform.position;
					global::BasePlayer basePlayer;
					if (this.targetEntity.ToNonNpcPlayer(out basePlayer))
					{
						lhs = basePlayer.eyes.HeadForward();
						position = basePlayer.eyes.position;
					}
					float num2 = Mathf.Acos(Vector3.Dot(lhs, (this.baseEntity.transform.position - position).normalized)) * 57.29578f * 2f;
					bool flag2 = num2 < ConVar.AI.watchedAngle;
					if (flag2)
					{
						this.timeNotWatched = 0f;
						this.timeWatched += deltaTime;
					}
					else
					{
						this.timeWatched = 0f;
						this.timeNotWatched += deltaTime;
					}
					bool flag3;
					if (flag2 && basePlayer != null && basePlayer.modelState.aiming && num2 < ConVar.AI.aimedAtAngle)
					{
						global::BaseMelee baseMelee = basePlayer.GetHeldEntity() as global::BaseMelee;
						flag3 = (baseMelee == null || baseMelee.canScareAiWhenAimed);
					}
					else
					{
						flag3 = false;
					}
					if (flag3)
					{
						this.timeNotAimedAt = 0f;
						this.timeAimedAt += deltaTime;
					}
					else
					{
						this.timeAimedAt = 0f;
						this.timeNotAimedAt += deltaTime;
					}
					this.isFirstAware = false;
					return;
				}
				this.timeWatched = 0f;
				this.timeNotWatched += deltaTime;
				this.timeAimedAt = 0f;
				this.timeNotAimedAt += deltaTime;
			}

			// Token: 0x060093A7 RID: 37799 RVA: 0x00348B44 File Offset: 0x00346D44
			private bool ShouldBeSurprised(Vector3 previousLastKnownPosition)
			{
				return this.timeNotAwareAndVisible > 4f && (Vector3.Angle(this.baseEntity.transform.forward, this.lastKnownPosition - this.baseEntity.transform.position) > 45f || Vector3.Distance(previousLastKnownPosition, this.lastKnownPosition) > 20f);
			}

			// Token: 0x04008CFB RID: 36091
			private const float maxPredictionTime = 1f;

			// Token: 0x04008CFC RID: 36092
			private bool isFirstAware;

			// Token: 0x04008CFD RID: 36093
			private global::BaseEntity baseEntity;

			// Token: 0x04008CFE RID: 36094
			private global::BaseEntity targetEntity;

			// Token: 0x04008CFF RID: 36095
			public Vector3 lastKnownPosition;

			// Token: 0x04008D00 RID: 36096
			public Vector3 predictedPosition;

			// Token: 0x04008D01 RID: 36097
			private const float maxClarity = 2f;

			// Token: 0x04008D0B RID: 36107
			private const float waterCheckInterval = 1f;

			// Token: 0x04008D0D RID: 36109
			private double? lastTimeInWaterUpdated;

			// Token: 0x04008D0E RID: 36110
			private double? lastTimeSurprised;
		}
	}
}
