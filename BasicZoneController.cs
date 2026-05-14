using System;
using System.Collections.Generic;
using Facepunch;
using Facepunch.Nexus;
using Facepunch.Nexus.Models;
using UnityEngine;

// Token: 0x02000F73 RID: 3955
public class BasicZoneController : global::ZoneController
{
	// Token: 0x060067DF RID: 26591 RVA: 0x002597B4 File Offset: 0x002579B4
	public BasicZoneController(NexusZoneClient zoneClient) : base(zoneClient)
	{
	}

	// Token: 0x060067E0 RID: 26592 RVA: 0x002597C0 File Offset: 0x002579C0
	public override string ChooseSpawnZone(ulong steamId, bool isAlreadyAssignedToThisZone)
	{
		if (this.ZoneClient.Zone.IsStarterZone())
		{
			return this.ZoneClient.Zone.Key;
		}
		string key = this.ZoneClient.Zone.Key;
		List<NexusZoneDetails> list = Pool.Get<List<NexusZoneDetails>>();
		this.GetStarterZones(list);
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			key = list[index].Key;
		}
		Pool.FreeUnmanaged<NexusZoneDetails>(ref list);
		return key;
	}

	// Token: 0x060067E1 RID: 26593 RVA: 0x0025983C File Offset: 0x00257A3C
	private void GetStarterZones(List<NexusZoneDetails> zones)
	{
		NexusZoneClient zoneClient = this.ZoneClient;
		bool flag;
		if (zoneClient == null)
		{
			flag = (null != null);
		}
		else
		{
			NexusDetails nexus = zoneClient.Nexus;
			flag = (((nexus != null) ? nexus.Zones : null) != null);
		}
		if (!flag)
		{
			return;
		}
		foreach (NexusZoneDetails nexusZoneDetails in this.ZoneClient.Nexus.Zones)
		{
			if (nexusZoneDetails.IsStarterZone())
			{
				zones.Add(nexusZoneDetails);
			}
		}
	}
}
