using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000878 RID: 2168
public class SurveyCharge : global::TimedExplosive
{
	// Token: 0x060049E8 RID: 18920 RVA: 0x001AFB38 File Offset: 0x001ADD38
	public override void Explode()
	{
		base.Explode();
		if (global::WaterLevel.Test(base.transform.position, true, true, this))
		{
			return;
		}
		global::ResourceDepositManager.ResourceDeposit orCreate = global::ResourceDepositManager.GetOrCreate(base.transform.position);
		if (orCreate == null)
		{
			return;
		}
		if (Time.realtimeSinceStartup - orCreate.lastSurveyTime < 10f)
		{
			return;
		}
		orCreate.lastSurveyTime = Time.realtimeSinceStartup;
		RaycastHit raycastHit;
		if (!global::TransformUtil.GetGroundInfo(base.transform.position, out raycastHit, 0.3f, 8388608, null))
		{
			return;
		}
		Vector3 point = raycastHit.point;
		Vector3 normal = raycastHit.normal;
		List<global::SurveyCrater> list = Pool.Get<List<global::SurveyCrater>>();
		global::Vis.Entities<global::SurveyCrater>(base.transform.position, 10f, list, 1, QueryTriggerInteraction.Collide);
		bool flag = list.Count > 0;
		Pool.FreeUnmanaged<global::SurveyCrater>(ref list);
		if (flag)
		{
			return;
		}
		bool flag2 = false;
		bool flag3 = false;
		foreach (global::ResourceDepositManager.ResourceDeposit.ResourceDepositEntry resourceDepositEntry in orCreate._resources)
		{
			if (resourceDepositEntry.spawnType == global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM && !resourceDepositEntry.isLiquid && resourceDepositEntry.amount >= 1000)
			{
				int num = Mathf.Clamp(Mathf.CeilToInt(2.5f / resourceDepositEntry.workNeeded * 10f), 0, 5);
				int iAmount = 1;
				flag2 = true;
				if (resourceDepositEntry.isLiquid)
				{
					flag3 = true;
				}
				for (int i = 0; i < num; i++)
				{
					global::Item item = global::ItemManager.Create(resourceDepositEntry.type, iAmount, 0UL, true);
					global::Item item2 = item;
					Interface.CallHook("OnSurveyGather", this, item);
					Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(20f, Vector3.up, true);
					item2.Drop(base.transform.position + Vector3.up * 1f, this.GetInheritedDropVelocity() + modifiedAimConeDirection * UnityEngine.Random.Range(5f, 10f), UnityEngine.Random.rotation).SetAngularVelocity(UnityEngine.Random.rotation.eulerAngles * 5f);
				}
			}
		}
		if (flag2)
		{
			string strPrefab = flag3 ? this.craterPrefab_Oil.resourcePath : this.craterPrefab.resourcePath;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(strPrefab, point, Quaternion.identity, true);
			if (baseEntity)
			{
				baseEntity.Spawn();
			}
		}
	}

	// Token: 0x04003646 RID: 13894
	public global::GameObjectRef craterPrefab;

	// Token: 0x04003647 RID: 13895
	public global::GameObjectRef craterPrefab_Oil;
}
