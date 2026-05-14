using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A3C RID: 2620
public class RoadBradleys : global::TriggeredEvent
{
	// Token: 0x0600532C RID: 21292 RVA: 0x001DC348 File Offset: 0x001DA548
	public int GetNumBradleys()
	{
		this.CleanList();
		return this.spawnedAPCs.Count;
	}

	// Token: 0x0600532D RID: 21293 RVA: 0x001DC35C File Offset: 0x001DA55C
	public int GetDesiredNumber()
	{
		return Mathf.CeilToInt(global::World.Size / 1000f) * 2;
	}

	// Token: 0x0600532E RID: 21294 RVA: 0x001DC374 File Offset: 0x001DA574
	private void CleanList()
	{
		for (int i = this.spawnedAPCs.Count - 1; i >= 0; i--)
		{
			if (this.spawnedAPCs[i] == null)
			{
				this.spawnedAPCs.RemoveAt(i);
			}
		}
	}

	// Token: 0x0600532F RID: 21295 RVA: 0x001DC3BC File Offset: 0x001DA5BC
	public override void RunEvent()
	{
		int numBradleys = this.GetNumBradleys();
		int num = this.GetDesiredNumber() - numBradleys;
		if (num <= 0)
		{
			return;
		}
		if (global::TerrainMeta.Path == null || global::TerrainMeta.Path.Roads.Count == 0)
		{
			return;
		}
		Debug.Log("[event] assets/prefabs/npc/m2bradley/bradleyapc.prefab");
		Debug.Log("Spawning :" + num.ToString() + "Bradleys");
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = Vector3.zero;
			global::PathList pathList = global::TerrainMeta.Path.Roads[UnityEngine.Random.Range(0, global::TerrainMeta.Path.Roads.Count)];
			vector = pathList.Path.Points[UnityEngine.Random.Range(0, pathList.Path.Points.Length)];
			global::BradleyAPC bradleyAPC = global::BradleyAPC.SpawnRoadDrivingBradley(vector, Quaternion.identity);
			if (bradleyAPC)
			{
				this.spawnedAPCs.Add(bradleyAPC);
			}
			else
			{
				string str = "Failed to spawn bradley at: ";
				Vector3 vector2 = vector;
				Debug.Log(str + vector2.ToString());
			}
		}
		global::RoadBradleys.StaticBradleyCount = this.spawnedAPCs.Count;
	}

	// Token: 0x06005330 RID: 21296 RVA: 0x001DC4DC File Offset: 0x001DA6DC
	public override void Kill()
	{
		base.Kill();
		foreach (global::BradleyAPC bradleyAPC in this.spawnedAPCs)
		{
			bradleyAPC.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x04004115 RID: 16661
	private List<global::BradleyAPC> spawnedAPCs = new List<global::BradleyAPC>();

	// Token: 0x04004116 RID: 16662
	public static int StaticBradleyCount;
}
