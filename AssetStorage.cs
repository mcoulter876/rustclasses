using System;
using UnityEngine;

// Token: 0x0200129D RID: 4765
public static class AssetStorage
{
	// Token: 0x06006F57 RID: 28503 RVA: 0x00278440 File Offset: 0x00276640
	public static void Save<T>(ref T asset, string path) where T : UnityEngine.Object
	{
		asset;
	}

	// Token: 0x06006F58 RID: 28504 RVA: 0x00278454 File Offset: 0x00276654
	public static void Save(ref Texture2D asset)
	{
	}

	// Token: 0x06006F59 RID: 28505 RVA: 0x00278458 File Offset: 0x00276658
	public static void Save(ref Texture2D asset, string path, bool linear, bool compress)
	{
		asset;
	}

	// Token: 0x06006F5A RID: 28506 RVA: 0x00278464 File Offset: 0x00276664
	public static void Load<T>(ref T asset, string path) where T : UnityEngine.Object
	{
	}

	// Token: 0x06006F5B RID: 28507 RVA: 0x00278468 File Offset: 0x00276668
	public static void Delete<T>(ref T asset) where T : UnityEngine.Object
	{
		if (!asset)
		{
			return;
		}
		UnityEngine.Object.Destroy(asset);
		asset = default(T);
	}
}
