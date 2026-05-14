using System;
using ConVar;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200188F RID: 6287
	public static class NpcPushHelper
	{
		// Token: 0x0600914A RID: 37194 RVA: 0x0033A700 File Offset: 0x00338900
		public static void CoordinatePush(global::BaseEntity coordinator, float maxDistance = 50f)
		{
			SenseComponent senseComponent;
			if (!coordinator.TryGetComponent<SenseComponent>(out senseComponent))
			{
				return;
			}
			NpcZoneComponent npcZoneComponent;
			if (!coordinator.TryGetComponent<NpcZoneComponent>(out npcZoneComponent))
			{
				return;
			}
			global::BaseEntity baseEntity;
			if (!senseComponent.FindTarget(out baseEntity))
			{
				return;
			}
			Vector3 item;
			if (!senseComponent.FindLKP(baseEntity, out item, false, false, true))
			{
				return;
			}
			global::BaseEntity baseEntity2;
			if (!NpcPushHelper.FindBestPartner(coordinator.transform.position, senseComponent, npcZoneComponent, out baseEntity2, maxDistance))
			{
				return;
			}
			Scientist2FSM scientist2FSM;
			if (!baseEntity2.TryGetComponent<Scientist2FSM>(out scientist2FSM))
			{
				return;
			}
			scientist2FSM.RushPositionTrans.Trigger(new ValueTuple<global::BaseEntity, Vector3>(baseEntity, item));
			NpcBarkComponent npcBarkComponent;
			if (ConVar.AI.npcBarksEnabled && coordinator.TryGetComponent<NpcBarkComponent>(out npcBarkComponent))
			{
				npcBarkComponent.PlayVoicelineFromCategory(ENPCVoicelineCategory.Push, baseEntity2);
			}
		}

		// Token: 0x0600914B RID: 37195 RVA: 0x0033A790 File Offset: 0x00338990
		public static bool FindBestPartner(Vector3 worldPosition, SenseComponent SenseComponent, NpcZoneComponent NpcZoneComponent, out global::BaseEntity bestPartner, float maxDistance)
		{
			bool result;
			using (TimeWarning.New("NpcPushHelper.FindBestPartner", 0))
			{
				bestPartner = null;
				using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
				{
					SenseComponent.GetPerceivedAllies(pooledList);
					float num = float.MaxValue;
					global::BaseEntity baseEntity = null;
					float num2 = float.MaxValue;
					global::BaseEntity baseEntity2 = null;
					foreach (global::BaseEntity baseEntity3 in pooledList)
					{
						float num3 = NpcPushHelper.DistanceWithExaggeratedY(worldPosition, baseEntity3.transform.position, 6f);
						if (num3 <= maxDistance)
						{
							if (num3 < num2)
							{
								num2 = num3;
								baseEntity2 = baseEntity3;
							}
							if (NpcZoneComponent.IsInSameZone(baseEntity3) && num3 < num)
							{
								num = num3;
								baseEntity = baseEntity3;
							}
						}
					}
					if (baseEntity2 == null && baseEntity == null)
					{
						result = false;
					}
					else
					{
						bestPartner = (baseEntity ?? baseEntity2);
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x0600914C RID: 37196 RVA: 0x0033A8A0 File Offset: 0x00338AA0
		private static float DistanceWithExaggeratedY(Vector3 a, Vector3 b, float yDistMultiplier = 6f)
		{
			float num = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
			float num2 = Mathf.Abs(a.y - b.y);
			return num + num2 * yDistMultiplier;
		}
	}
}
