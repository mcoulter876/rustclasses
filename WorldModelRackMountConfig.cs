using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BDD RID: 3037
public class WorldModelRackMountConfig : MonoBehaviour
{
	// Token: 0x060059C6 RID: 22982 RVA: 0x001FD954 File Offset: 0x001FBB54
	public static global::WorldModelRackMountConfig GetForItemDef(global::ItemDefinition itemDef)
	{
		global::GameObjectRef worldModelPrefab = itemDef.worldModelPrefab;
		if (!worldModelPrefab.isValid)
		{
			return null;
		}
		return worldModelPrefab.Get().GetComponent<global::WorldModelRackMountConfig>();
	}

	// Token: 0x060059C7 RID: 22983 RVA: 0x001FD980 File Offset: 0x001FBB80
	public void ApplyTransformDefaults(Transform displayItem)
	{
		if (displayItem == null)
		{
			return;
		}
		if (this.OverrideScale)
		{
			displayItem.localScale = this.Scale;
		}
		displayItem.localPosition = this.VerticalMountLocalOffset;
		displayItem.localEulerAngles = this.VerticalMountLocalRotation;
	}

	// Token: 0x060059C8 RID: 22984 RVA: 0x001FD9B8 File Offset: 0x001FBBB8
	public global::WorldModelRackMountConfig.CustomPosition FindCustomRackPosition(global::WeaponRack.SpecialRackType rackType)
	{
		if (this.CustomPositions == null)
		{
			return null;
		}
		foreach (global::WorldModelRackMountConfig.CustomPosition customPosition in this.CustomPositions)
		{
			if (customPosition.RackType == rackType)
			{
				return customPosition;
			}
		}
		return null;
	}

	// Token: 0x040047A7 RID: 18343
	public List<global::WeaponRack.RackType> ExcludedRackTypes = new List<global::WeaponRack.RackType>();

	// Token: 0x040047A8 RID: 18344
	public Vector3 CenterOffsfet;

	// Token: 0x040047A9 RID: 18345
	public Vector3 LeftOffset;

	// Token: 0x040047AA RID: 18346
	public Vector3 VerticalMountLocalRotation;

	// Token: 0x040047AB RID: 18347
	public Vector3 VerticalMountLocalOffset;

	// Token: 0x040047AC RID: 18348
	public int XSize = 3;

	// Token: 0x040047AD RID: 18349
	public int YSize = 2;

	// Token: 0x040047AE RID: 18350
	public int ZSize = 1;

	// Token: 0x040047AF RID: 18351
	public List<global::PegConfig> Pegs = new List<global::PegConfig>();

	// Token: 0x040047B0 RID: 18352
	public List<global::PegConfig> VerticalPegs = new List<global::PegConfig>();

	// Token: 0x040047B1 RID: 18353
	public bool OverrideScale;

	// Token: 0x040047B2 RID: 18354
	public Vector3 Scale = Vector3.one;

	// Token: 0x040047B3 RID: 18355
	public bool UseManualRenderBounds;

	// Token: 0x040047B4 RID: 18356
	public Bounds ManualRenderBounds;

	// Token: 0x040047B5 RID: 18357
	public bool CanReloadOnWeaponRack = true;

	// Token: 0x040047B6 RID: 18358
	[Header("Special Rack Types")]
	public List<global::WorldModelRackMountConfig.CustomPosition> CustomPositions = new List<global::WorldModelRackMountConfig.CustomPosition>();

	// Token: 0x02000BDE RID: 3038
	[Serializable]
	public class CustomPosition
	{
		// Token: 0x040047B7 RID: 18359
		public global::WeaponRack.SpecialRackType RackType;

		// Token: 0x040047B8 RID: 18360
		public Vector3 CenterOffset;

		// Token: 0x040047B9 RID: 18361
		public Vector3 Rotation;
	}
}
