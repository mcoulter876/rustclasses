using System;
using System.Collections.Generic;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000A38 RID: 2616
public class RFManager
{
	// Token: 0x0600530E RID: 21262 RVA: 0x001DBA18 File Offset: 0x001D9C18
	public static int ClampFrequency(int freq)
	{
		return Mathf.Clamp(freq, global::RFManager.minFreq, global::RFManager.maxFreq);
	}

	// Token: 0x0600530F RID: 21263 RVA: 0x001DBA2C File Offset: 0x001D9C2C
	public static HashSet<global::IRFObject> GetListenerSet(int frequency)
	{
		frequency = global::RFManager.ClampFrequency(frequency);
		HashSet<global::IRFObject> hashSet;
		if (!global::RFManager._listeners.TryGetValue(frequency, out hashSet))
		{
			hashSet = new HashSet<global::IRFObject>();
			global::RFManager._listeners[frequency] = hashSet;
		}
		return hashSet;
	}

	// Token: 0x06005310 RID: 21264 RVA: 0x001DBA64 File Offset: 0x001D9C64
	public static HashSet<global::IRFObject> GetBroadcasterSet(int frequency)
	{
		frequency = global::RFManager.ClampFrequency(frequency);
		HashSet<global::IRFObject> hashSet;
		if (!global::RFManager._broadcasters.TryGetValue(frequency, out hashSet))
		{
			hashSet = new HashSet<global::IRFObject>();
			global::RFManager._broadcasters[frequency] = hashSet;
		}
		return hashSet;
	}

	// Token: 0x06005311 RID: 21265 RVA: 0x001DBA9C File Offset: 0x001D9C9C
	public static void AddListener(int frequency, global::IRFObject obj)
	{
		frequency = global::RFManager.ClampFrequency(frequency);
		if (Interface.CallHook("OnRfListenerAdd", obj, frequency) != null)
		{
			return;
		}
		if (!global::RFManager.GetListenerSet(frequency).Add(obj))
		{
			return;
		}
		bool flag;
		bool on = global::RFManager._isFrequencyBroadcasting.TryGetValue(frequency, out flag) && flag;
		obj.RFSignalUpdate(on);
		Interface.CallHook("OnRfListenerAdded", obj, frequency);
	}

	// Token: 0x06005312 RID: 21266 RVA: 0x001DBB00 File Offset: 0x001D9D00
	public static void RemoveListener(int frequency, global::IRFObject obj)
	{
		frequency = global::RFManager.ClampFrequency(frequency);
		if (Interface.CallHook("OnRfListenerRemove", obj, frequency) != null)
		{
			return;
		}
		if (global::RFManager.GetListenerSet(frequency).Remove(obj))
		{
			obj.RFSignalUpdate(false);
			Interface.CallHook("OnRfListenerRemoved", obj, frequency);
		}
	}

	// Token: 0x06005313 RID: 21267 RVA: 0x001DBB54 File Offset: 0x001D9D54
	public static void AddBroadcaster(int frequency, global::IRFObject obj)
	{
		frequency = global::RFManager.ClampFrequency(frequency);
		if (Interface.CallHook("OnRfBroadcasterAdd", obj, frequency) != null)
		{
			return;
		}
		HashSet<global::IRFObject> broadcasterSet = global::RFManager.GetBroadcasterSet(frequency);
		if (broadcasterSet.RemoveWhere((global::IRFObject b) => b == null || !b.IsValidEntityReference<global::IRFObject>()) > 0)
		{
			Debug.LogWarning(string.Format("Found null entries in the RF broadcaster set for frequency {0}... cleaning up.", frequency));
		}
		if (broadcasterSet.Add(obj))
		{
			Interface.CallHook("OnRfBroadcasterAdded", obj, frequency);
			bool flag;
			if (!global::RFManager._isFrequencyBroadcasting.TryGetValue(frequency, out flag) || !flag)
			{
				global::RFManager._isFrequencyBroadcasting[frequency] = true;
				global::RFManager.UpdateListenersForFrequency(frequency, true);
			}
		}
	}

	// Token: 0x06005314 RID: 21268 RVA: 0x001DBC00 File Offset: 0x001D9E00
	public static void RemoveBroadcaster(int frequency, global::IRFObject obj)
	{
		frequency = global::RFManager.ClampFrequency(frequency);
		if (Interface.CallHook("OnRfBroadcasterRemove", obj, frequency) != null)
		{
			return;
		}
		HashSet<global::IRFObject> broadcasterSet = global::RFManager.GetBroadcasterSet(frequency);
		if (broadcasterSet.RemoveWhere((global::IRFObject b) => b == null || !b.IsValidEntityReference<global::IRFObject>()) > 0)
		{
			Debug.LogWarning(string.Format("Found null entries in the RF broadcaster set for frequency {0}... cleaning up.", frequency));
		}
		if (broadcasterSet.Remove(obj))
		{
			Interface.CallHook("OnRfBroadcasterRemoved", obj, frequency);
			if (broadcasterSet.Count == 0)
			{
				global::RFManager._isFrequencyBroadcasting[frequency] = false;
				global::RFManager.UpdateListenersForFrequency(frequency, false);
			}
		}
	}

	// Token: 0x06005315 RID: 21269 RVA: 0x001DBCA4 File Offset: 0x001D9EA4
	private static void UpdateListenersForFrequency(int frequency, bool isBroadcasting)
	{
		HashSet<global::IRFObject> listenerSet = global::RFManager.GetListenerSet(frequency);
		listenerSet.RemoveWhere((global::IRFObject l) => l == null || !l.IsValidEntityReference<global::IRFObject>());
		foreach (global::IRFObject irfobject in listenerSet)
		{
			irfobject.RFSignalUpdate(isBroadcasting);
		}
	}

	// Token: 0x06005316 RID: 21270 RVA: 0x001DBD1C File Offset: 0x001D9F1C
	public static bool IsReserved(int frequency)
	{
		return frequency >= global::RFManager.reserveRangeMin && frequency <= global::RFManager.reserveRangeMax;
	}

	// Token: 0x06005317 RID: 21271 RVA: 0x001DBD34 File Offset: 0x001D9F34
	public static void ReserveErrorPrint(global::BasePlayer player)
	{
		player.ShowToast(global::GameTip.Styles.Error, global::RFManager.reservedFrequencyPhrase, false, new string[]
		{
			global::RFManager.reserveRangeMin.ToString(),
			global::RFManager.reserveRangeMax.ToString()
		});
	}

	// Token: 0x06005318 RID: 21272 RVA: 0x001DBD64 File Offset: 0x001D9F64
	public static void ChangeFrequency(int oldFrequency, int newFrequency, global::IRFObject obj, bool isListener, bool isOn = true)
	{
		newFrequency = global::RFManager.ClampFrequency(newFrequency);
		if (isListener)
		{
			global::RFManager.RemoveListener(oldFrequency, obj);
			if (isOn)
			{
				global::RFManager.AddListener(newFrequency, obj);
				return;
			}
		}
		else
		{
			global::RFManager.RemoveBroadcaster(oldFrequency, obj);
			if (isOn)
			{
				global::RFManager.AddBroadcaster(newFrequency, obj);
			}
		}
	}

	// Token: 0x040040FE RID: 16638
	private static readonly Dictionary<int, HashSet<global::IRFObject>> _listeners = new Dictionary<int, HashSet<global::IRFObject>>();

	// Token: 0x040040FF RID: 16639
	private static readonly Dictionary<int, HashSet<global::IRFObject>> _broadcasters = new Dictionary<int, HashSet<global::IRFObject>>();

	// Token: 0x04004100 RID: 16640
	private static readonly Dictionary<int, bool> _isFrequencyBroadcasting = new Dictionary<int, bool>();

	// Token: 0x04004101 RID: 16641
	public static int minFreq = 1;

	// Token: 0x04004102 RID: 16642
	public static int maxFreq = 999999;

	// Token: 0x04004103 RID: 16643
	private static int reserveRangeMin = 4760;

	// Token: 0x04004104 RID: 16644
	private static int reserveRangeMax = 4790;

	// Token: 0x04004105 RID: 16645
	public static Translate.Phrase reservedFrequencyPhrase = new Translate.Phrase("rf.reservedfrequency", "Channels {0} to {1} are restricted");
}
