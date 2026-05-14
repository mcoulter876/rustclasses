using System;

// Token: 0x020005DB RID: 1499
public class ModelConditionTest_Wallpaper : global::ModelConditionTest
{
	// Token: 0x06003F7A RID: 16250 RVA: 0x001805F0 File Offset: 0x0017E7F0
	public override bool DoTest(global::BaseEntity ent)
	{
		global::BuildingBlock buildingBlock = ent as global::BuildingBlock;
		if (buildingBlock == null)
		{
			return false;
		}
		bool flag = buildingBlock.HasWallpaper(this.softSide ? 0 : 1);
		if (!this.wantsWallpaper)
		{
			return !flag;
		}
		return flag;
	}

	// Token: 0x04002BEF RID: 11247
	public bool wantsWallpaper = true;

	// Token: 0x04002BF0 RID: 11248
	public bool softSide;
}
