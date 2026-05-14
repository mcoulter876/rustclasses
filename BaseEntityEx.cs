using System;

// Token: 0x020007AD RID: 1965
public static class BaseEntityEx
{
	// Token: 0x060045FB RID: 17915 RVA: 0x0019E92C File Offset: 0x0019CB2C
	public static bool IsValidEntityReference<T>(this T obj) where T : class
	{
		return obj as global::BaseEntity != null;
	}

	// Token: 0x060045FC RID: 17916 RVA: 0x0019E940 File Offset: 0x0019CB40
	public static bool HasEntityInParents(this global::BaseEntity ent, global::BaseEntity toFind)
	{
		if (ent == null || toFind == null)
		{
			return false;
		}
		if (ent == toFind)
		{
			return true;
		}
		NetworkableId otherID = (toFind.net != null) ? toFind.net.ID : NetworkableId.EmptyId;
		if (!otherID.IsValid)
		{
			global::BaseEntity parentEntity = ent.GetParentEntity();
			while (parentEntity != null)
			{
				if (parentEntity == toFind)
				{
					return true;
				}
				parentEntity = parentEntity.GetParentEntity();
			}
			return false;
		}
		if (ent.EqualNetID(otherID))
		{
			return true;
		}
		global::BaseEntity parentEntity2 = ent.GetParentEntity();
		while (parentEntity2 != null)
		{
			if (parentEntity2 == toFind || parentEntity2.EqualNetID(otherID))
			{
				return true;
			}
			parentEntity2 = parentEntity2.GetParentEntity();
		}
		return false;
	}
}
