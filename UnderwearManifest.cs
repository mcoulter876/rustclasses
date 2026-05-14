using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000FEF RID: 4079
[CreateAssetMenu(menuName = "Rust/Underwear Manifest")]
public class UnderwearManifest : ScriptableObject
{
	// Token: 0x06006A02 RID: 27138 RVA: 0x00269048 File Offset: 0x00267248
	public static global::UnderwearManifest Get()
	{
		if (global::UnderwearManifest.instance == null)
		{
			global::UnderwearManifest.instance = Resources.Load<global::UnderwearManifest>("UnderwearManifest");
		}
		return global::UnderwearManifest.instance;
	}

	// Token: 0x06006A03 RID: 27139 RVA: 0x0026906C File Offset: 0x0026726C
	public void PrintManifest()
	{
		Debug.Log("MANIFEST CONTENTS");
		foreach (global::Underwear underwear in this.underwears)
		{
			Debug.Log("Underwear name : " + underwear.shortname + " underwear ID : " + underwear.GetID().ToString());
		}
	}

	// Token: 0x06006A04 RID: 27140 RVA: 0x002690EC File Offset: 0x002672EC
	public global::Underwear GetUnderwear(uint id)
	{
		foreach (global::Underwear underwear in this.underwears)
		{
			if (underwear.GetID() == id)
			{
				return underwear;
			}
		}
		return null;
	}

	// Token: 0x06006A05 RID: 27141 RVA: 0x00269148 File Offset: 0x00267348
	public global::Underwear GetUnderwearWithSkinId(int skinId)
	{
		foreach (global::Underwear underwear in this.underwears)
		{
			if (underwear.steamItem != null && underwear.steamItem.id == skinId)
			{
				return underwear;
			}
		}
		return null;
	}

	// Token: 0x04005AA7 RID: 23207
	public static global::UnderwearManifest instance;

	// Token: 0x04005AA8 RID: 23208
	public List<global::Underwear> underwears;
}
