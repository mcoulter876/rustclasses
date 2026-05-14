using System;
using UnityEngine;

// Token: 0x0200131C RID: 4892
public class SwapRPG : MonoBehaviour
{
	// Token: 0x0600715B RID: 29019 RVA: 0x00280BC8 File Offset: 0x0027EDC8
	public void SelectRPGType(int iType)
	{
		GameObject[] array = this.rpgModels;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		this.rpgModels[iType].SetActive(true);
	}

	// Token: 0x0600715C RID: 29020 RVA: 0x00280C04 File Offset: 0x0027EE04
	public void UpdateAmmoType(global::ItemDefinition ammoType)
	{
		if (this.curAmmoType == ammoType.shortname)
		{
			return;
		}
		this.curAmmoType = ammoType.shortname;
		string a = this.curAmmoType;
		if (!(a == "ammo.rocket.basic"))
		{
			if (a == "ammo.rocket.fire")
			{
				this.SelectRPGType(1);
				return;
			}
			if (a == "ammo.rocket.hv")
			{
				this.SelectRPGType(2);
				return;
			}
			if (a == "ammo.rocket.smoke")
			{
				this.SelectRPGType(3);
				return;
			}
		}
		this.SelectRPGType(0);
	}

	// Token: 0x04006A07 RID: 27143
	public GameObject[] rpgModels;

	// Token: 0x04006A08 RID: 27144
	[NonSerialized]
	private string curAmmoType = "";

	// Token: 0x0200131D RID: 4893
	public enum RPGType
	{
		// Token: 0x04006A0A RID: 27146
		One,
		// Token: 0x04006A0B RID: 27147
		Two,
		// Token: 0x04006A0C RID: 27148
		Three,
		// Token: 0x04006A0D RID: 27149
		Four
	}
}
