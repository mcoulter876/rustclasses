using System;
using Facepunch;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200186D RID: 6253
	[Serializable]
	public class State_ScriptedNade : FSMStateBase
	{
		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x0600908E RID: 37006 RVA: 0x003356FC File Offset: 0x003338FC
		private static NavMeshPath Path
		{
			get
			{
				NavMeshPath result;
				if ((result = State_ScriptedNade._path) == null)
				{
					result = (State_ScriptedNade._path = new NavMeshPath());
				}
				return result;
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x0600908F RID: 37007 RVA: 0x00335714 File Offset: 0x00333914
		private NpcBarkComponent BarkComponent
		{
			get
			{
				NpcBarkComponent result;
				if ((result = this._barkComponent) == null)
				{
					result = (this._barkComponent = this.Owner.GetComponent<NpcBarkComponent>());
				}
				return result;
			}
		}

		// Token: 0x06009090 RID: 37008 RVA: 0x00335740 File Offset: 0x00333940
		public override EFSMStateStatus OnStateEnter()
		{
			this.currentHint = null;
			Vector3 lkp;
			if (!base.Senses.FindTargetLKP(out lkp, false, true, true))
			{
				return EFSMStateStatus.Failure;
			}
			NpcZone npcZone = NpcZone.GetForPoint(this.Owner, lkp, false);
			NpcZoneComponent npcZoneComponent;
			if (this.Owner.TryGetComponent<NpcZoneComponent>(out npcZoneComponent) && npcZoneComponent.zone != null)
			{
				if (npcZone == null)
				{
					npcZone = npcZoneComponent.zone;
				}
				else if (npcZoneComponent.zone != npcZone)
				{
					return EFSMStateStatus.Failure;
				}
			}
			if (npcZone == null)
			{
				return EFSMStateStatus.Failure;
			}
			EFSMStateStatus result;
			using (PooledList<NpcLevelScript> pooledList = Pool.Get<PooledList<NpcLevelScript>>())
			{
				npcZone.GetComponentsInChildren<NpcLevelScript>(pooledList);
				if (pooledList.Count == 0)
				{
					result = EFSMStateStatus.Failure;
				}
				else
				{
					using (PooledList<NpcGrenadePositionHint> pooledList2 = Pool.Get<PooledList<NpcGrenadePositionHint>>())
					{
						foreach (NpcLevelScript npcLevelScript in pooledList)
						{
							bool flag = false;
							foreach (NpcLevelTrigger npcLevelTrigger in npcLevelScript.linkedTriggers)
							{
								BoxCollider boxCollider;
								if (npcLevelTrigger.isActiveAndEnabled && npcLevelTrigger.TryGetComponent<BoxCollider>(out boxCollider) && Vector3.Distance(boxCollider.ClosestPoint(lkp), lkp) <= 2f)
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								foreach (NpcPositionHint npcPositionHint in npcLevelScript.positionHints)
								{
									if (npcPositionHint.isActiveAndEnabled)
									{
										NpcGrenadePositionHint npcGrenadePositionHint = npcPositionHint as NpcGrenadePositionHint;
										if (npcGrenadePositionHint != null && Vector3.Distance(npcGrenadePositionHint.landingPoint.transform.position, lkp) <= 6f)
										{
											pooledList2.Add(npcGrenadePositionHint);
										}
									}
								}
							}
						}
						if (pooledList2.Count == 0)
						{
							result = EFSMStateStatus.Failure;
						}
						else
						{
							pooledList2.Sort((NpcGrenadePositionHint a, NpcGrenadePositionHint b) => (a.transform.position - lkp).sqrMagnitude.CompareTo((b.transform.position - lkp).sqrMagnitude));
							float num = float.PositiveInfinity;
							NpcGrenadePositionHint npcGrenadePositionHint2 = null;
							foreach (NpcGrenadePositionHint npcGrenadePositionHint3 in pooledList2)
							{
								if (base.Agent.CalculatePathCustom(npcGrenadePositionHint3.transform.position, State_ScriptedNade.Path))
								{
									float pathLength = State_ScriptedNade.Path.GetPathLength();
									if (pathLength < num)
									{
										num = pathLength;
										npcGrenadePositionHint2 = npcGrenadePositionHint3;
									}
								}
							}
							if (npcGrenadePositionHint2 == null)
							{
								result = EFSMStateStatus.Failure;
							}
							else if (!base.Agent.SetDestination(npcGrenadePositionHint2.transform.position, false))
							{
								result = EFSMStateStatus.Failure;
							}
							else
							{
								base.Agent.SetSpeed(LimitedTurnNavAgent.Speeds.Run);
								this.currentHint = npcGrenadePositionHint2;
								result = EFSMStateStatus.None;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06009091 RID: 37009 RVA: 0x00335A90 File Offset: 0x00333C90
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			if (base.Agent.IsFollowingPath)
			{
				return EFSMStateStatus.None;
			}
			NpcGrenade npcGrenade = global::GameManager.server.CreateEntity(this.deployedGrenadePrefab.resourcePath, base.Senses.EyePosition, this.Owner.transform.rotation, true) as NpcGrenade;
			if (npcGrenade == null)
			{
				return EFSMStateStatus.Failure;
			}
			npcGrenade.SetCreatorEntity(this.Owner);
			npcGrenade.grenadeHint = this.currentHint;
			npcGrenade.Spawn();
			base.Blackboard.Add("ThrownScriptedNadeRecently", 60f);
			using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
			{
				base.Senses.GetPerceivedAllies(pooledList);
				foreach (global::BaseEntity baseEntity in pooledList)
				{
					baseEntity.GetComponent<BlackboardComponent>().Add("ThrownScriptedNadeRecently", 60f);
				}
			}
			NpcPushHelper.CoordinatePush(this.Owner, 50f);
			return EFSMStateStatus.Success;
		}

		// Token: 0x04008A8B RID: 35467
		public global::GameObjectRef deployedGrenadePrefab;

		// Token: 0x04008A8C RID: 35468
		public const string thrownGrenadeKey = "ThrownScriptedNadeRecently";

		// Token: 0x04008A8D RID: 35469
		private const float explosionRadius = 6f;

		// Token: 0x04008A8E RID: 35470
		private const float cooldown = 60f;

		// Token: 0x04008A8F RID: 35471
		private static NavMeshPath _path;

		// Token: 0x04008A90 RID: 35472
		private NpcBarkComponent _barkComponent;

		// Token: 0x04008A91 RID: 35473
		private NpcGrenadePositionHint currentHint;
	}
}
