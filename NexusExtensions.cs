using System;
using Facepunch.Nexus.Models;
using UnityEngine;

// Token: 0x02000F77 RID: 3959
public static class NexusExtensions
{
	// Token: 0x060067F7 RID: 26615 RVA: 0x00259C54 File Offset: 0x00257E54
	public static Vector2 Position(this ZoneDetails zone)
	{
		return new Vector2((float)zone.PositionX, (float)zone.PositionY);
	}

	// Token: 0x060067F8 RID: 26616 RVA: 0x00259C6C File Offset: 0x00257E6C
	public static Vector2 Position(this NexusZoneDetails zone)
	{
		return new Vector2((float)zone.PositionX, (float)zone.PositionY);
	}
}
