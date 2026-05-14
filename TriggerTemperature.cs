using System;
using ConVar;
using UnityEngine;

// Token: 0x02000BA0 RID: 2976
public class TriggerTemperature : global::TriggerBase
{
	// Token: 0x060058F3 RID: 22771 RVA: 0x001F73E4 File Offset: 0x001F55E4
	private void OnValidate()
	{
		if (base.GetComponent<SphereCollider>() != null)
		{
			this.triggerSize = base.GetComponent<SphereCollider>().radius * base.transform.localScale.y;
			return;
		}
		Vector3 v = Vector3.Scale(base.GetComponent<BoxCollider>().size, base.transform.localScale);
		this.triggerSize = v.Max() * 0.5f;
	}

	// Token: 0x060058F4 RID: 22772 RVA: 0x001F7450 File Offset: 0x001F5650
	public float WorkoutTemperature(Vector3 position, float oldTemperature)
	{
		if (this.sunlightBlocker)
		{
			float time = ConVar.Env.time;
			if (time >= this.blockMinHour && time <= this.blockMaxHour)
			{
				Vector3 position2 = TOD_Sky.Instance.Components.SunTransform.position;
				if (!global::GamePhysics.LineOfSight(position, position2, 256, null))
				{
					return oldTemperature - this.sunlightBlockAmount;
				}
			}
			return oldTemperature;
		}
		float value = Vector3.Distance(base.gameObject.transform.position, position);
		float t = Mathf.InverseLerp(this.triggerSize, this.minSize, value);
		return Mathf.Lerp(oldTemperature, this.Temperature, t);
	}

	// Token: 0x060058F5 RID: 22773 RVA: 0x001F74E4 File Offset: 0x001F56E4
	public override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x04004697 RID: 18071
	public float Temperature = 50f;

	// Token: 0x04004698 RID: 18072
	public float triggerSize;

	// Token: 0x04004699 RID: 18073
	public float minSize;

	// Token: 0x0400469A RID: 18074
	public bool sunlightBlocker;

	// Token: 0x0400469B RID: 18075
	public float sunlightBlockAmount;

	// Token: 0x0400469C RID: 18076
	[Range(0f, 24f)]
	public float blockMinHour = 8.5f;

	// Token: 0x0400469D RID: 18077
	[Range(0f, 24f)]
	public float blockMaxHour = 18.5f;
}
