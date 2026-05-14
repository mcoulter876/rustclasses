using System;
using UnityEngine;

// Token: 0x020008D8 RID: 2264
public class ExcavatorServerEffects : MonoBehaviour
{
	// Token: 0x06004C40 RID: 19520 RVA: 0x001BBE0C File Offset: 0x001BA00C
	public void Awake()
	{
		global::ExcavatorServerEffects.instance = this;
		global::ExcavatorServerEffects.SetMining(false, true);
	}

	// Token: 0x06004C41 RID: 19521 RVA: 0x001BBE1C File Offset: 0x001BA01C
	public void OnDestroy()
	{
		global::ExcavatorServerEffects.instance = null;
	}

	// Token: 0x06004C42 RID: 19522 RVA: 0x001BBE24 File Offset: 0x001BA024
	public static void SetMining(bool isMining, bool force = false)
	{
		if (global::ExcavatorServerEffects.instance == null)
		{
			return;
		}
		foreach (global::TriggerBase triggerBase in global::ExcavatorServerEffects.instance.miningTriggers)
		{
			if (!(triggerBase == null))
			{
				triggerBase.gameObject.SetActive(isMining);
			}
		}
	}

	// Token: 0x040038EB RID: 14571
	public static global::ExcavatorServerEffects instance;

	// Token: 0x040038EC RID: 14572
	public global::TriggerBase[] miningTriggers;
}
