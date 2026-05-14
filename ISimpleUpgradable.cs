using System;
using System.Collections.Generic;

// Token: 0x020007EE RID: 2030
public interface ISimpleUpgradable
{
	// Token: 0x060047CB RID: 18379
	bool UpgradingEnabled();

	// Token: 0x060047CC RID: 18380
	bool CanUpgrade(global::BasePlayer player, global::ItemDefinition upgradeItem);

	// Token: 0x060047CD RID: 18381
	bool CostIsItem();

	// Token: 0x060047CE RID: 18382
	void DoUpgrade(global::BasePlayer player, global::ItemDefinition upgradeItem);

	// Token: 0x060047CF RID: 18383
	List<global::ItemDefinition> GetUpgradeItems();
}
