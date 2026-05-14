using System;

// Token: 0x020007B5 RID: 1973
public static class ArrowItemDefinitions
{
	// Token: 0x17000532 RID: 1330
	// (get) Token: 0x0600461E RID: 17950 RVA: 0x0019F494 File Offset: 0x0019D694
	public static global::ItemDefinition WoodenArrowItemDef
	{
		get
		{
			global::ItemDefinition result;
			if ((result = global::ArrowItemDefinitions._woodenArrowItemDef) == null)
			{
				result = (global::ArrowItemDefinitions._woodenArrowItemDef = global::ItemManager.FindItemDefinition("ammo_arrow"));
			}
			return result;
		}
	}

	// Token: 0x17000533 RID: 1331
	// (get) Token: 0x0600461F RID: 17951 RVA: 0x0019F4B0 File Offset: 0x0019D6B0
	public static global::ItemDefinition BoneArrowItemDef
	{
		get
		{
			global::ItemDefinition result;
			if ((result = global::ArrowItemDefinitions._boneArrowItemDef) == null)
			{
				result = (global::ArrowItemDefinitions._boneArrowItemDef = global::ItemManager.FindItemDefinition("arrow.bone"));
			}
			return result;
		}
	}

	// Token: 0x17000534 RID: 1332
	// (get) Token: 0x06004620 RID: 17952 RVA: 0x0019F4CC File Offset: 0x0019D6CC
	public static global::ItemDefinition FireArrowItemDef
	{
		get
		{
			global::ItemDefinition result;
			if ((result = global::ArrowItemDefinitions._fireArrowItemDef) == null)
			{
				result = (global::ArrowItemDefinitions._fireArrowItemDef = global::ItemManager.FindItemDefinition("arrow.fire"));
			}
			return result;
		}
	}

	// Token: 0x17000535 RID: 1333
	// (get) Token: 0x06004621 RID: 17953 RVA: 0x0019F4E8 File Offset: 0x0019D6E8
	public static global::ItemDefinition HvArrowItemDef
	{
		get
		{
			global::ItemDefinition result;
			if ((result = global::ArrowItemDefinitions._hvArrowItemDef) == null)
			{
				result = (global::ArrowItemDefinitions._hvArrowItemDef = global::ItemManager.FindItemDefinition("arrow.hv"));
			}
			return result;
		}
	}

	// Token: 0x17000536 RID: 1334
	// (get) Token: 0x06004622 RID: 17954 RVA: 0x0019F504 File Offset: 0x0019D704
	public static global::ItemDefinition PoisonArrowItemDef
	{
		get
		{
			global::ItemDefinition result;
			if ((result = global::ArrowItemDefinitions._poisonArrowItemDef) == null)
			{
				result = (global::ArrowItemDefinitions._poisonArrowItemDef = global::ItemManager.FindItemDefinition("ammo_arrow_poison"));
			}
			return result;
		}
	}

	// Token: 0x17000537 RID: 1335
	// (get) Token: 0x06004623 RID: 17955 RVA: 0x0019F520 File Offset: 0x0019D720
	public static global::ItemDefinition StoneArrowItemDef
	{
		get
		{
			global::ItemDefinition result;
			if ((result = global::ArrowItemDefinitions._stoneArrowItemDef) == null)
			{
				result = (global::ArrowItemDefinitions._stoneArrowItemDef = global::ItemManager.FindItemDefinition("ammo_arrow_stone"));
			}
			return result;
		}
	}

	// Token: 0x04003319 RID: 13081
	private static global::ItemDefinition _woodenArrowItemDef;

	// Token: 0x0400331A RID: 13082
	private static global::ItemDefinition _boneArrowItemDef;

	// Token: 0x0400331B RID: 13083
	private static global::ItemDefinition _fireArrowItemDef;

	// Token: 0x0400331C RID: 13084
	private static global::ItemDefinition _hvArrowItemDef;

	// Token: 0x0400331D RID: 13085
	private static global::ItemDefinition _poisonArrowItemDef;

	// Token: 0x0400331E RID: 13086
	private static global::ItemDefinition _stoneArrowItemDef;
}
