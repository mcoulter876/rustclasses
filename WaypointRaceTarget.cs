using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000414 RID: 1044
public class WaypointRaceTarget : MonoBehaviour
{
	// Token: 0x06003733 RID: 14131 RVA: 0x0015C060 File Offset: 0x0015A260
	private void Start()
	{
		string text = base.gameObject.name.ToLower();
		if (!global::WaypointRaceTarget.allPoints.TryAdd(text, base.transform))
		{
			Debug.Log("Unable to add waypoint marker " + text + ", needs a unique name");
		}
	}

	// Token: 0x06003734 RID: 14132 RVA: 0x0015C0A8 File Offset: 0x0015A2A8
	public static void GetWaypoints(string filter, List<Transform> found, int max = 20)
	{
		string key = string.Empty;
		for (int i = 0; i < max; i++)
		{
			key = string.Format("{0}{1}", filter.ToLower(), i);
			Transform item;
			if (global::WaypointRaceTarget.allPoints.TryGetValue(key, out item))
			{
				found.Add(item);
			}
		}
	}

	// Token: 0x0400230B RID: 8971
	private static Dictionary<string, Transform> allPoints = new Dictionary<string, Transform>();
}
