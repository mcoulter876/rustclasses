using System;
using System.Collections.Generic;
using Facepunch.BurstCloth;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x0200032F RID: 815
public class BurstClothHitBoxCollision : BurstCloth, IClientComponent, IPrefabPreProcess
{
	// Token: 0x0600338C RID: 13196 RVA: 0x0014C628 File Offset: 0x0014A828
	private static void BreakCapsuleIntoSpheres(Transform transform, Vector3 pointA, Vector3 pointB, Vector3 up, float halfHeight, float radius, List<SphereParams> sphereColliders)
	{
		Vector3 vector = pointA - up * radius;
		Vector3 position = pointB + up * radius;
		sphereColliders.Add(new SphereParams
		{
			Transform = transform,
			Point = transform.InverseTransformPoint(vector),
			Radius = radius
		});
		sphereColliders.Add(new SphereParams
		{
			Transform = transform,
			Point = transform.InverseTransformPoint(position),
			Radius = radius
		});
		Vector3 a = vector - up * radius;
		int num = Mathf.CeilToInt(math.max((2f * halfHeight - 4f * radius) / radius, 1f));
		for (int i = 0; i < num; i++)
		{
			sphereColliders.Add(new SphereParams
			{
				Transform = transform,
				Point = transform.InverseTransformPoint(a - up * ((float)i * radius)),
				Radius = radius
			});
		}
	}

	// Token: 0x0600338D RID: 13197 RVA: 0x0014C73C File Offset: 0x0014A93C
	protected override void GatherColliders(List<SphereParams> sphereColliders)
	{
	}

	// Token: 0x170003A8 RID: 936
	// (get) Token: 0x0600338E RID: 13198 RVA: 0x0014C740 File Offset: 0x0014A940
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600338F RID: 13199 RVA: 0x0014C744 File Offset: 0x0014A944
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
	}

	// Token: 0x04001E83 RID: 7811
	[Header("Rust Wearable BurstCloth")]
	public bool UseLocalGravity = true;

	// Token: 0x04001E84 RID: 7812
	public float GravityStrength = 0.8f;

	// Token: 0x04001E85 RID: 7813
	public float DefaultLength = 1f;

	// Token: 0x04001E86 RID: 7814
	public float MountedLengthMultiplier;

	// Token: 0x04001E87 RID: 7815
	public float DuckedLengthMultiplier = 0.5f;

	// Token: 0x04001E88 RID: 7816
	public float CorpseLengthMultiplier = 0.2f;

	// Token: 0x04001E89 RID: 7817
	public Transform UpAxis;

	// Token: 0x04001E8A RID: 7818
	[Header("Collision")]
	public Transform ColliderRoot;

	// Token: 0x04001E8B RID: 7819
	[Tooltip("Keywords in bone names which should be ignored for collision")]
	public string[] IgnoreKeywords;
}
