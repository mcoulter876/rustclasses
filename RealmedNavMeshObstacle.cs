using System;
using Rust.Ai;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200051B RID: 1307
public class RealmedNavMeshObstacle : global::BasePrefab
{
	// Token: 0x06003CEF RID: 15599 RVA: 0x00174FE4 File Offset: 0x001731E4
	public override void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (bundling)
		{
			return;
		}
		base.PreProcess(process, rootObj, name, serverside, clientside, false);
		if (base.isServer && this.Obstacle)
		{
			if (Rust.Ai.AiManager.nav_disable)
			{
				process.RemoveComponent(this.Obstacle);
				this.Obstacle = null;
			}
			else if (Rust.Ai.AiManager.nav_obstacles_carve_state >= 2)
			{
				this.Obstacle.carving = true;
			}
			else if (Rust.Ai.AiManager.nav_obstacles_carve_state == 1)
			{
				this.Obstacle.carving = (this.Obstacle.gameObject.layer == 21);
			}
			else
			{
				this.Obstacle.carving = false;
			}
		}
		process.RemoveComponent(this);
	}

	// Token: 0x04002807 RID: 10247
	public NavMeshObstacle Obstacle;
}
