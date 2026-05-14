using System;
using Facepunch.Extend;
using UnityEngine;

// Token: 0x02000DB5 RID: 3509
[RequireComponent(typeof(global::TerrainMeta))]
public abstract class TerrainExtension : MonoBehaviour
{
	// Token: 0x0600610F RID: 24847 RVA: 0x00226A94 File Offset: 0x00224C94
	public void Init(Terrain terrain, global::TerrainConfig config)
	{
		this.terrain = terrain;
		this.config = config;
	}

	// Token: 0x06006110 RID: 24848 RVA: 0x00226AA4 File Offset: 0x00224CA4
	public virtual void Setup()
	{
	}

	// Token: 0x06006111 RID: 24849 RVA: 0x00226AA8 File Offset: 0x00224CA8
	public virtual void PostSetup()
	{
	}

	// Token: 0x06006112 RID: 24850 RVA: 0x00226AAC File Offset: 0x00224CAC
	public void LogSize(object obj, ulong size)
	{
		Type type = obj.GetType();
		Debug.Log(((type != null) ? type.ToString() : null) + " allocated: " + size.FormatBytes(false));
	}

	// Token: 0x04005050 RID: 20560
	[NonSerialized]
	public bool isInitialized;

	// Token: 0x04005051 RID: 20561
	internal Terrain terrain;

	// Token: 0x04005052 RID: 20562
	internal global::TerrainConfig config;
}
