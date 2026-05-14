using System;
using UnityEngine;

// Token: 0x020005B2 RID: 1458
public class ConditionalModelWallpaper : global::ConditionalModel
{
	// Token: 0x06003EF6 RID: 16118 RVA: 0x0017D110 File Offset: 0x0017B310
	public override GameObject InstantiateSkin(global::BaseEntity parent)
	{
		if (!this.onServer && this.isServer)
		{
			return null;
		}
		GameObject gameObject = this.gameManager.CreatePrefab(this.prefab.resourcePath, parent.transform, false, true);
		if (gameObject != null)
		{
			gameObject.transform.localPosition = this.worldPosition;
			gameObject.transform.localRotation = this.worldRotation;
			global::BuildingBlock buildingBlock = parent as global::BuildingBlock;
			if (buildingBlock != null)
			{
				global::ItemDefinition itemDefForCategory = global::WallpaperSettings.GetItemDefForCategory(global::WallpaperPlanner.Settings.GetCategory(buildingBlock, this.softSide ? 0 : 1));
				global::SkinHelpers.SetSkin(gameObject, itemDefForCategory, this.softSide ? buildingBlock.wallpaperID : buildingBlock.wallpaperID2);
				float num = this.softSide ? buildingBlock.wallpaperRotation : buildingBlock.wallpaperRotation2;
				if (num != 0f)
				{
					Vector3 localEulerAngles = gameObject.transform.localEulerAngles;
					localEulerAngles.y += num;
					gameObject.transform.localRotation = Quaternion.Euler(localEulerAngles);
				}
				gameObject.AwakeFromInstantiate();
			}
		}
		return gameObject;
	}

	// Token: 0x06003EF7 RID: 16119 RVA: 0x0017D21C File Offset: 0x0017B41C
	protected override Type GetIndexedType()
	{
		return typeof(global::ConditionalModel);
	}

	// Token: 0x04002ADC RID: 10972
	public bool softSide;
}
