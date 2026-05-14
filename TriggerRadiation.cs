using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000B9A RID: 2970
public class TriggerRadiation : global::TriggerBase
{
	// Token: 0x170006F2 RID: 1778
	// (get) Token: 0x060058D3 RID: 22739 RVA: 0x001F6AF8 File Offset: 0x001F4CF8
	public bool UseColliderScale
	{
		get
		{
			return this.DontScaleRadiationSize;
		}
	}

	// Token: 0x170006F3 RID: 1779
	// (get) Token: 0x060058D4 RID: 22740 RVA: 0x001F6B00 File Offset: 0x001F4D00
	private bool UseSphere
	{
		get
		{
			if (this.sphereCollider == null)
			{
				this.sphereCollider = base.GetComponent<SphereCollider>();
			}
			return this.sphereCollider != null;
		}
	}

	// Token: 0x170006F4 RID: 1780
	// (get) Token: 0x060058D5 RID: 22741 RVA: 0x001F6B28 File Offset: 0x001F4D28
	private bool UseBox
	{
		get
		{
			if (this.boxCollider == null)
			{
				this.boxCollider = base.GetComponent<BoxCollider>();
			}
			return this.boxCollider != null;
		}
	}

	// Token: 0x060058D6 RID: 22742 RVA: 0x001F6B50 File Offset: 0x001F4D50
	protected override void Awake()
	{
		base.Awake();
		this.boxCollider = base.GetComponent<BoxCollider>();
		this.sphereCollider = base.GetComponent<SphereCollider>();
	}

	// Token: 0x060058D7 RID: 22743 RVA: 0x001F6B70 File Offset: 0x001F4D70
	private float GetRadiationRadius()
	{
		if (!(this.sphereCollider != null))
		{
			return 0f;
		}
		if (this.UseColliderScale)
		{
			return this.sphereCollider.radius;
		}
		return this.sphereCollider.radius * base.transform.localScale.Max();
	}

	// Token: 0x060058D8 RID: 22744 RVA: 0x001F6BC4 File Offset: 0x001F4DC4
	[return: TupleElementNames(new string[]
	{
		"center",
		"extents"
	})]
	private ValueTuple<Vector3, Vector3> GetRadiationBounds()
	{
		if (this.boxCollider == null)
		{
			return new ValueTuple<Vector3, Vector3>(Vector3.zero, Vector3.zero);
		}
		Vector3 item = base.transform.TransformPoint(this.boxCollider.center);
		Vector3 item2 = Vector3.Scale(this.boxCollider.size * 0.5f, base.transform.lossyScale);
		return new ValueTuple<Vector3, Vector3>(item, item2);
	}

	// Token: 0x060058D9 RID: 22745 RVA: 0x001F6C34 File Offset: 0x001F4E34
	private float GetRadiationAmount()
	{
		if (this.RadiationAmountOverride > 0f)
		{
			return this.RadiationAmountOverride;
		}
		return global::Radiation.GetRadiation(this.radiationTier);
	}

	// Token: 0x060058DA RID: 22746 RVA: 0x001F6C58 File Offset: 0x001F4E58
	public float GetRadiationForPosition(Vector3 position, float radProtection, global::BaseEntity forEntity)
	{
		if (this.ApplyLocalHeightCheck && base.transform.InverseTransformPoint(position).y < this.MinLocalHeight)
		{
			return 0f;
		}
		if (this.IgnoreAboveGroundPlayers && !forEntity.IsUnderground(true))
		{
			return 0f;
		}
		if (this.UseLOSCheck && !global::GamePhysics.LineOfSight(base.gameObject.transform.position, position, 2097152, null))
		{
			return 0f;
		}
		float radiationAmount = this.GetRadiationAmount();
		float num = 0f;
		if (this.UseSphere)
		{
			float radiationRadius = this.GetRadiationRadius();
			float value = this.IncreaseDamageNearCenter ? Vector3.Distance(base.gameObject.transform.position, position) : 0f;
			num = Mathf.InverseLerp(radiationRadius, radiationRadius * (1f - this.falloff), value);
		}
		else if (this.UseBox)
		{
			ValueTuple<Vector3, Vector3> radiationBounds = this.GetRadiationBounds();
			Vector3 vector = Quaternion.Inverse(base.transform.rotation) * (position - radiationBounds.Item1);
			Vector3 vector2 = new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
			Vector3 item = radiationBounds.Item2;
			Vector3 vector3 = radiationBounds.Item2;
			if (this.usePerAxisFalloff)
			{
				vector3.x = Mathf.Max(0f, item.x - this.falloffPerAxis.x);
				vector3.y = Mathf.Max(0f, item.y - this.falloffPerAxis.y);
				vector3.z = Mathf.Max(0f, item.z - this.falloffPerAxis.z);
			}
			else
			{
				vector3 = item * (1f - this.falloff);
			}
			if (vector2.x <= vector3.x && vector2.y <= vector3.y && vector2.z <= vector3.z)
			{
				num = 1f;
			}
			else if (vector2.x <= item.x && vector2.y <= item.y && vector2.z <= item.z)
			{
				float a = (item.x == vector3.x) ? 1f : Mathf.Clamp01(Mathf.InverseLerp(item.x, vector3.x, vector2.x));
				float a2 = (item.y == vector3.y) ? 1f : Mathf.Clamp01(Mathf.InverseLerp(item.y, vector3.y, vector2.y));
				float b = (item.z == vector3.z) ? 1f : Mathf.Clamp01(Mathf.InverseLerp(item.z, vector3.z, vector2.z));
				num = Mathf.Min(a, Mathf.Min(a2, b));
			}
			else
			{
				num = 0f;
			}
		}
		float num2 = radiationAmount;
		if (!this.BypassArmor)
		{
			num2 = global::Radiation.GetRadiationAfterProtection(radiationAmount, radProtection);
		}
		return num2 * num;
	}

	// Token: 0x060058DB RID: 22747 RVA: 0x001F6F70 File Offset: 0x001F5170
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
		if (!(baseEntity is global::BaseCombatEntity))
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x04004683 RID: 18051
	[Tooltip("Higher the tier, higher the radiations.")]
	public global::Radiation.Tier radiationTier = global::Radiation.Tier.LOW;

	// Token: 0x04004684 RID: 18052
	[Tooltip("The radiation amount is determined by the radiation tier, setting this will ignore the tier and use that value instead.")]
	public float RadiationAmountOverride;

	// Token: 0x04004685 RID: 18053
	public bool BypassArmor;

	// Token: 0x04004686 RID: 18054
	[Min(0f)]
	[Space]
	[Tooltip("The fraction of the radius where we fade in from 0-1 dosage.")]
	public float falloff = 0.1f;

	// Token: 0x04004687 RID: 18055
	public bool usePerAxisFalloff;

	// Token: 0x04004688 RID: 18056
	public Vector3 falloffPerAxis;

	// Token: 0x04004689 RID: 18057
	[Space]
	[FormerlySerializedAs("UseColliderRadius")]
	[Tooltip("Use sphere collider size instead of the transform scale. For sphere triggers only (doesn't make sense for boxes)")]
	public bool DontScaleRadiationSize;

	// Token: 0x0400468A RID: 18058
	public bool UseLOSCheck;

	// Token: 0x0400468B RID: 18059
	[Tooltip("For sphere triggers only. If enabled, player will take more rads when close to the center of the volume.")]
	public bool IncreaseDamageNearCenter = true;

	// Token: 0x0400468C RID: 18060
	public bool ApplyLocalHeightCheck;

	// Token: 0x0400468D RID: 18061
	public bool IgnoreAboveGroundPlayers;

	// Token: 0x0400468E RID: 18062
	[Tooltip("For sprinklers needing an half sphere trigger.")]
	public float MinLocalHeight;

	// Token: 0x0400468F RID: 18063
	private SphereCollider sphereCollider;

	// Token: 0x04004690 RID: 18064
	private BoxCollider boxCollider;
}
