using System;
using EasyRoads3Dv3;
using UnityEngine;

// Token: 0x02001344 RID: 4932
public class ERVegetationStudio : ScriptableObject
{
	// Token: 0x06007199 RID: 29081 RVA: 0x002825A8 File Offset: 0x002807A8
	public static bool VegetationStudio()
	{
		return false;
	}

	// Token: 0x0600719A RID: 29082 RVA: 0x002825AC File Offset: 0x002807AC
	public static bool VegetationStudioPro()
	{
		return false;
	}

	// Token: 0x0600719B RID: 29083 RVA: 0x002825B0 File Offset: 0x002807B0
	public static void CreateVegetationMaskLine(GameObject go, float grassPerimeter, float plantPerimeter, float treePerimeter, float objectPerimeter, float largeObjectPerimeter)
	{
	}

	// Token: 0x0600719C RID: 29084 RVA: 0x002825B4 File Offset: 0x002807B4
	public static void UpdateVegetationMaskLine(GameObject go, ERVSData[] vsData, float grassPerimeter, float plantPerimeter, float treePerimeter, float objectPerimeter, float largeObjectPerimeter)
	{
	}

	// Token: 0x0600719D RID: 29085 RVA: 0x002825B8 File Offset: 0x002807B8
	public static void UpdateHeightmap(Bounds bounds)
	{
	}

	// Token: 0x0600719E RID: 29086 RVA: 0x002825BC File Offset: 0x002807BC
	public static void RemoveVegetationMaskLine(GameObject go)
	{
	}

	// Token: 0x0600719F RID: 29087 RVA: 0x002825C0 File Offset: 0x002807C0
	public static void CreateBiomeArea(GameObject go, float distance, float blendDistance, float noise)
	{
	}

	// Token: 0x060071A0 RID: 29088 RVA: 0x002825C4 File Offset: 0x002807C4
	public static void UpdateBiomeArea(GameObject go, ERVSData[] vsData, float distance, float blendDistance, float noise)
	{
	}

	// Token: 0x060071A1 RID: 29089 RVA: 0x002825C8 File Offset: 0x002807C8
	public static void RemoveBiomeArea(GameObject go)
	{
	}
}
