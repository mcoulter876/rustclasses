using System;
using UnityEngine;

// Token: 0x020004C6 RID: 1222
public class HumanPathFinder : global::BasePathFinder
{
	// Token: 0x06003ABB RID: 15035 RVA: 0x0016A514 File Offset: 0x00168714
	public void Init(global::BaseEntity npc)
	{
		this.npc = npc;
	}

	// Token: 0x06003ABC RID: 15036 RVA: 0x0016A520 File Offset: 0x00168720
	public override global::AIMovePoint GetBestRoamPoint(Vector3 anchorPos, Vector3 currentPos, Vector3 currentDirection, float anchorClampDistance, float lookupMaxRange = 20f)
	{
		global::AIInformationZone aiinformationZone = null;
		global::HumanNPC humanNPC = this.npc as global::HumanNPC;
		if (humanNPC != null)
		{
			if (humanNPC.VirtualInfoZone != null)
			{
				aiinformationZone = humanNPC.VirtualInfoZone;
			}
			else
			{
				aiinformationZone = humanNPC.GetInformationZone(currentPos);
			}
		}
		if (aiinformationZone == null)
		{
			return null;
		}
		return this.GetBestRoamPoint(aiinformationZone, anchorPos, currentPos, currentDirection, anchorClampDistance, lookupMaxRange);
	}

	// Token: 0x06003ABD RID: 15037 RVA: 0x0016A578 File Offset: 0x00168778
	private global::AIMovePoint GetBestRoamPoint(global::AIInformationZone aiZone, Vector3 anchorPos, Vector3 currentPos, Vector3 currentDirection, float clampDistance, float lookupMaxRange)
	{
		if (aiZone == null)
		{
			return null;
		}
		bool flag = clampDistance > -1f;
		float num = float.NegativeInfinity;
		global::AIPoint aipoint = null;
		int num2;
		global::AIPoint[] movePointsInRange = aiZone.GetMovePointsInRange(anchorPos, lookupMaxRange, out num2);
		if (movePointsInRange == null || num2 <= 0)
		{
			return null;
		}
		for (int i = 0; i < num2; i++)
		{
			global::AIPoint aipoint2 = movePointsInRange[i];
			if (aipoint2.transform.parent.gameObject.activeSelf)
			{
				float num3 = Mathf.Abs(currentPos.y - aipoint2.transform.position.y);
				bool flag2 = currentPos.y < global::WaterSystem.OceanLevel;
				if (flag2 || ((flag2 || aipoint2.transform.position.y >= global::WaterSystem.OceanLevel) && (currentPos.y < global::WaterSystem.OceanLevel || num3 <= 5f)))
				{
					float num4 = 0f;
					float value = Vector3.Dot(currentDirection, Vector3Ex.Direction2D(aipoint2.transform.position, currentPos));
					num4 += Mathf.InverseLerp(-1f, 1f, value) * 100f;
					if (!aipoint2.InUse())
					{
						num4 += 1000f;
					}
					num4 += (1f - Mathf.InverseLerp(1f, 10f, num3)) * 100f;
					float num5 = Vector3.Distance(currentPos, aipoint2.transform.position);
					if (num5 <= 1f)
					{
						num4 -= 3000f;
					}
					if (flag)
					{
						float num6 = Vector3.Distance(anchorPos, aipoint2.transform.position);
						if (num6 <= clampDistance)
						{
							num4 += 1000f;
							num4 += (1f - Mathf.InverseLerp(0f, clampDistance, num6)) * 200f * UnityEngine.Random.Range(0.8f, 1f);
						}
					}
					else if (num5 > 3f)
					{
						num4 += Mathf.InverseLerp(3f, lookupMaxRange, num5) * 50f;
					}
					if (num4 > num)
					{
						aipoint = aipoint2;
						num = num4;
					}
				}
			}
		}
		return aipoint as global::AIMovePoint;
	}

	// Token: 0x0400265E RID: 9822
	private global::BaseEntity npc;
}
