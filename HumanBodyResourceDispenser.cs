using System;

// Token: 0x02000807 RID: 2055
public class HumanBodyResourceDispenser : global::ResourceDispenser
{
	// Token: 0x06004816 RID: 18454 RVA: 0x001A8F08 File Offset: 0x001A7108
	public override bool OverrideOwnership(global::Item item, global::AttackEntity weapon)
	{
		if (item != null && item.info.shortname == "skull.human")
		{
			global::PlayerCorpse component = base.GetComponent<global::PlayerCorpse>();
			if (component)
			{
				item.name = global::HumanBodyResourceDispenser.CreateSkullName(component.playerName);
				item.streamerName = global::HumanBodyResourceDispenser.CreateSkullName(component.streamerName);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004817 RID: 18455 RVA: 0x001A8F64 File Offset: 0x001A7164
	public static string CreateSkullName(string playerName)
	{
		return "Skull of \"" + playerName + "\"";
	}
}
