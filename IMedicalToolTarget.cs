using System;

// Token: 0x020007BC RID: 1980
public interface IMedicalToolTarget
{
	// Token: 0x0600462F RID: 17967
	global::BaseEntity GetEntity();

	// Token: 0x06004630 RID: 17968
	bool IsAlive();

	// Token: 0x06004631 RID: 17969 RVA: 0x0019F6F0 File Offset: 0x0019D8F0
	bool IsValidMedicalToolItem(global::ItemDefinition itemDef)
	{
		return true;
	}

	// Token: 0x06004632 RID: 17970
	void OnMedicalToolApplied(global::BasePlayer fromPlayer, global::ItemDefinition itemDef, global::ItemModConsumable consumable, global::MedicalTool medicalToolEntity, bool canRevive);
}
