using System;

// Token: 0x020007BF RID: 1983
public class Keycard : global::AttackEntity
{
	// Token: 0x17000538 RID: 1336
	// (get) Token: 0x06004637 RID: 17975 RVA: 0x0019F6FC File Offset: 0x0019D8FC
	public int accessLevel
	{
		get
		{
			global::Item item = this.GetItem();
			if (item == null)
			{
				return 0;
			}
			global::ItemModKeycard component = item.info.GetComponent<global::ItemModKeycard>();
			if (component == null)
			{
				return 0;
			}
			return component.accessLevel;
		}
	}
}
