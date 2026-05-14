using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000A98 RID: 2712
[ExecuteInEditMode]
public class EnvironmentVolume : MonoBehaviour, IPrefabPreProcess
{
	// Token: 0x17000692 RID: 1682
	// (get) Token: 0x0600549C RID: 21660 RVA: 0x001E33B4 File Offset: 0x001E15B4
	// (set) Token: 0x0600549D RID: 21661 RVA: 0x001E33BC File Offset: 0x001E15BC
	public Vector3 FalloffPositive { get; private set; } = Vector3.zero;

	// Token: 0x17000693 RID: 1683
	// (get) Token: 0x0600549E RID: 21662 RVA: 0x001E33C8 File Offset: 0x001E15C8
	// (set) Token: 0x0600549F RID: 21663 RVA: 0x001E33D0 File Offset: 0x001E15D0
	public Vector3 FalloffNegative { get; private set; } = Vector3.zero;

	// Token: 0x17000694 RID: 1684
	// (get) Token: 0x060054A0 RID: 21664 RVA: 0x001E33DC File Offset: 0x001E15DC
	// (set) Token: 0x060054A1 RID: 21665 RVA: 0x001E33E4 File Offset: 0x001E15E4
	public global::EnvironmentVolume.VolumeShape SpatialVolumeShape { get; private set; }

	// Token: 0x17000695 RID: 1685
	// (get) Token: 0x060054A2 RID: 21666 RVA: 0x001E33F0 File Offset: 0x001E15F0
	// (set) Token: 0x060054A3 RID: 21667 RVA: 0x001E33F8 File Offset: 0x001E15F8
	public float AmbientMultiplier { get; private set; }

	// Token: 0x17000696 RID: 1686
	// (get) Token: 0x060054A4 RID: 21668 RVA: 0x001E3404 File Offset: 0x001E1604
	// (set) Token: 0x060054A5 RID: 21669 RVA: 0x001E340C File Offset: 0x001E160C
	public float ReflectionMultiplier { get; private set; }

	// Token: 0x17000697 RID: 1687
	// (get) Token: 0x060054A6 RID: 21670 RVA: 0x001E3418 File Offset: 0x001E1618
	// (set) Token: 0x060054A7 RID: 21671 RVA: 0x001E3420 File Offset: 0x001E1620
	public float CombinedMultiplier { get; private set; }

	// Token: 0x17000698 RID: 1688
	// (get) Token: 0x060054A8 RID: 21672 RVA: 0x001E342C File Offset: 0x001E162C
	// (set) Token: 0x060054A9 RID: 21673 RVA: 0x001E3434 File Offset: 0x001E1634
	public bool NoSunlight { get; private set; }

	// Token: 0x17000699 RID: 1689
	// (get) Token: 0x060054AA RID: 21674 RVA: 0x001E3440 File Offset: 0x001E1640
	// (set) Token: 0x060054AB RID: 21675 RVA: 0x001E3448 File Offset: 0x001E1648
	public bool PropertiesCached { get; private set; }

	// Token: 0x1700069A RID: 1690
	// (get) Token: 0x060054AC RID: 21676 RVA: 0x001E3454 File Offset: 0x001E1654
	// (set) Token: 0x060054AD RID: 21677 RVA: 0x001E345C File Offset: 0x001E165C
	public bool IsDynamic { get; private set; }

	// Token: 0x1700069B RID: 1691
	// (get) Token: 0x060054AE RID: 21678 RVA: 0x001E3468 File Offset: 0x001E1668
	// (set) Token: 0x060054AF RID: 21679 RVA: 0x001E3470 File Offset: 0x001E1670
	public Collider trigger { get; private set; }

	// Token: 0x1700069C RID: 1692
	// (get) Token: 0x060054B0 RID: 21680 RVA: 0x001E347C File Offset: 0x001E167C
	public bool IsSpatialVolume
	{
		get
		{
			return (this.Type & global::EnvironmentType.SpatiallyAware) > (global::EnvironmentType)0;
		}
	}

	// Token: 0x060054B1 RID: 21681 RVA: 0x001E3490 File Offset: 0x001E1690
	private void OnValidate()
	{
		this.PropertiesCached = false;
		this.UpdateVolumeTransformationAndBounds();
	}

	// Token: 0x1700069D RID: 1693
	// (get) Token: 0x060054B2 RID: 21682 RVA: 0x001E34A0 File Offset: 0x001E16A0
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060054B3 RID: 21683 RVA: 0x001E34A4 File Offset: 0x001E16A4
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (!clientside || !this.IsSpatialVolume || base.gameObject == null)
		{
			return;
		}
		if (base.GetComponent<global::EnvironmentVolumeLOD>() == null)
		{
			base.gameObject.AddComponent<global::EnvironmentVolumeLOD>();
		}
	}

	// Token: 0x060054B4 RID: 21684 RVA: 0x001E34DC File Offset: 0x001E16DC
	protected void Awake()
	{
		this.UpdateTrigger();
	}

	// Token: 0x060054B5 RID: 21685 RVA: 0x001E34E4 File Offset: 0x001E16E4
	protected void OnEnable()
	{
		if (this.trigger && !this.trigger.enabled)
		{
			this.trigger.enabled = true;
		}
		global::NetworkVisibilityGrid.RegisterEnvironmentVolume(this);
		this.UpdateVolumeTransformationAndBounds();
		if (this.IsDynamic && SingletonComponent<global::EnvironmentManager>.Instance)
		{
			SingletonComponent<global::EnvironmentManager>.Instance.RegisterDynamicVolume(this);
		}
	}

	// Token: 0x060054B6 RID: 21686 RVA: 0x001E3544 File Offset: 0x001E1744
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void UpdateVolumeTransformationAndBounds()
	{
		float3 @float = this.Size;
		float3 float2 = this.Center;
		float4x4 float4x = base.transform.localToWorldMatrix;
		bool flag = this.IsSpatialVolume && this.SpatialVolumeShape == global::EnvironmentVolume.VolumeShape.Capsule;
		global::EnvironmentVolumeMath.UpdateVolumeTransformationAndBoundsBurst(@float, float2, float4x, flag, out this.VolumeTransformation, out this.VolumeTransformationInverse, out this.VolumePosition, out this.VolumeBounds);
	}

	// Token: 0x060054B7 RID: 21687 RVA: 0x001E35B4 File Offset: 0x001E17B4
	protected void OnDisable()
	{
		if (this.trigger && this.trigger.enabled)
		{
			this.trigger.enabled = false;
		}
		if (this.IsDynamic && SingletonComponent<global::EnvironmentManager>.Instance)
		{
			SingletonComponent<global::EnvironmentManager>.Instance.UnregisterDynamicVolume(this);
		}
	}

	// Token: 0x060054B8 RID: 21688 RVA: 0x001E3608 File Offset: 0x001E1808
	public void CacheVolumeProperties(global::EnvironmentVolumePropertiesCollection properties)
	{
		if (this.PropertiesCached)
		{
			return;
		}
		this.PropertiesCached = true;
		this.NoSunlight = ((this.Type & global::EnvironmentType.NoSunlight) != (global::EnvironmentType)0 || (this.Type & global::EnvironmentType.TrainTunnels) > (global::EnvironmentType)0);
		this.CombinedMultiplier = this.AmbientMultiplier * this.ReflectionMultiplier;
	}

	// Token: 0x060054B9 RID: 21689 RVA: 0x001E365C File Offset: 0x001E185C
	public void UpdateTrigger()
	{
		if (!this.trigger)
		{
			this.trigger = base.gameObject.GetComponent<Collider>();
		}
		if (!this.trigger)
		{
			this.trigger = base.gameObject.AddComponent<BoxCollider>();
		}
		this.trigger.isTrigger = true;
		BoxCollider boxCollider = this.trigger as BoxCollider;
		if (boxCollider)
		{
			boxCollider.center = this.Center;
			boxCollider.size = this.Size;
		}
	}

	// Token: 0x0400426E RID: 17006
	private static readonly Vector3[] volumeCorners = new Vector3[]
	{
		new Vector3(-0.5f, -0.5f, -0.5f),
		new Vector3(0.5f, -0.5f, -0.5f),
		new Vector3(0.5f, 0.5f, -0.5f),
		new Vector3(-0.5f, 0.5f, -0.5f),
		new Vector3(-0.5f, -0.5f, 0.5f),
		new Vector3(0.5f, -0.5f, 0.5f),
		new Vector3(0.5f, 0.5f, 0.5f),
		new Vector3(-0.5f, 0.5f, 0.5f)
	};

	// Token: 0x0400426F RID: 17007
	[InspectorFlags]
	public global::EnvironmentType Type = global::EnvironmentType.Underground;

	// Token: 0x04004270 RID: 17008
	[InspectorFlags]
	public global::NetworkGroupType NetworkType;

	// Token: 0x04004271 RID: 17009
	public Vector3 Center = Vector3.zero;

	// Token: 0x04004272 RID: 17010
	public Vector3 Size = Vector3.one;

	// Token: 0x04004276 RID: 17014
	[NonSerialized]
	public float4x4 VolumeTransformation;

	// Token: 0x04004277 RID: 17015
	[NonSerialized]
	public float4x4 VolumeTransformationInverse;

	// Token: 0x04004278 RID: 17016
	[NonSerialized]
	public float3 VolumePosition;

	// Token: 0x04004279 RID: 17017
	[NonSerialized]
	public Bounds VolumeBounds;

	// Token: 0x02000A99 RID: 2713
	public enum VolumeShape
	{
		// Token: 0x04004282 RID: 17026
		Cube,
		// Token: 0x04004283 RID: 17027
		Sphere,
		// Token: 0x04004284 RID: 17028
		Capsule
	}
}
