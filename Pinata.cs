using System;
using UnityEngine;

// Token: 0x02000400 RID: 1024
public class Pinata : global::BaseCombatEntity
{
	// Token: 0x060036E6 RID: 14054 RVA: 0x0015A9B0 File Offset: 0x00158BB0
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		foreach (global::ItemAmount itemAmount in global::PrefabAttribute.server.Find<global::PinataPayouts>(this.prefabID).GetPayout().Reward)
		{
			if (itemAmount.itemDef != null)
			{
				global::ItemManager.Create(itemAmount.itemDef, (int)itemAmount.amount, 0UL, true).CreateWorldObject(this.DropPoint.position + UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(0f, this.DropPointRadius), default(Quaternion), null, 0U);
			}
		}
	}

	// Token: 0x040022BA RID: 8890
	public Transform DropPoint;

	// Token: 0x040022BB RID: 8891
	public float DropPointRadius;

	// Token: 0x040022BC RID: 8892
	[Header("Hit Animation")]
	public float TotalSwingTime = 0.6f;

	// Token: 0x040022BD RID: 8893
	public float SwingForce = 45f;

	// Token: 0x040022BE RID: 8894
	public Transform SwingTransform;

	// Token: 0x040022BF RID: 8895
	public AnimationCurve SwingCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0.5f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x040022C0 RID: 8896
	[Header("Visual")]
	public global::Pinata.VisualThreshold[] Thresholds;

	// Token: 0x040022C1 RID: 8897
	public LineRenderer Line;

	// Token: 0x040022C2 RID: 8898
	public Transform DestroyEffectSpawnPos;

	// Token: 0x040022C3 RID: 8899
	public float HangLength = -1.863f;

	// Token: 0x040022C4 RID: 8900
	public global::GameObjectRef FinalDestroyEffect;

	// Token: 0x02000401 RID: 1025
	[Serializable]
	public struct VisualThreshold
	{
		// Token: 0x040022C5 RID: 8901
		public GameObject Root;

		// Token: 0x040022C6 RID: 8902
		public global::GameObjectRef DestroyEffect;

		// Token: 0x040022C7 RID: 8903
		[Range(0f, 1f)]
		public float HealthGreaterThan;
	}
}
