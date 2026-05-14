using System;
using UnityEngine;

// Token: 0x02000821 RID: 2081
[CreateAssetMenu(menuName = "Scriptable Object/Water Catcher Rates", fileName = "Water Catcher Collection Rates.asset")]
public class WaterCatcherCollectRate : ScriptableObject
{
	// Token: 0x040034ED RID: 13549
	[Tooltip("Base collection rate that happens at all times")]
	public float baseRate = 0.25f;

	// Token: 0x040034EE RID: 13550
	[Tooltip("Additional rate during rain")]
	public float rainRate = 1f;

	// Token: 0x040034EF RID: 13551
	[Tooltip("Additional rate during snow")]
	public float snowRate = 0.5f;

	// Token: 0x040034F0 RID: 13552
	[Tooltip("Additional rate during fog. Fog water is also collected indoors")]
	public float fogRate = 2f;
}
