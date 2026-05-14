using System;
using UnityEngine;

// Token: 0x020006E7 RID: 1767
public class DevMovePlayer : global::BaseMonoBehaviour
{
	// Token: 0x0600431D RID: 17181 RVA: 0x00193854 File Offset: 0x00191A54
	public void Awake()
	{
		this.randRun = UnityEngine.Random.Range(5f, 10f);
		this.player = base.GetComponent<global::BasePlayer>();
		if (this.Waypoints.Length != 0)
		{
			this.destination = this.Waypoints[0].position;
		}
		else
		{
			this.destination = base.transform.position;
		}
		if (this.player.isClient)
		{
			return;
		}
		if (this.player.eyes == null)
		{
			this.player.eyes = this.player.GetComponent<global::PlayerEyes>();
		}
		base.Invoke(new Action(this.LateSpawn), 1f);
	}

	// Token: 0x0600431E RID: 17182 RVA: 0x00193900 File Offset: 0x00191B00
	public void LateSpawn()
	{
		global::Item item = global::ItemManager.CreateByName("rifle.semiauto", 1, 0UL);
		this.player.inventory.GiveItem(item, this.player.inventory.containerBelt, global::GiveItemOptions.None);
		this.player.UpdateActiveItem(item.uid);
		this.player.health = 100f;
	}

	// Token: 0x0600431F RID: 17183 RVA: 0x00193960 File Offset: 0x00191B60
	public void SetWaypoints(Transform[] wps)
	{
		this.Waypoints = wps;
		this.destination = wps[0].position;
	}

	// Token: 0x06004320 RID: 17184 RVA: 0x00193978 File Offset: 0x00191B78
	public void Update()
	{
		if (this.player.isClient)
		{
			return;
		}
		if (!this.player.IsAlive() || this.player.IsWounded())
		{
			return;
		}
		if (Vector3.Distance(this.destination, base.transform.position) < 0.25f)
		{
			if (this.moveRandomly)
			{
				this.waypointIndex = UnityEngine.Random.Range(0, this.Waypoints.Length);
			}
			else
			{
				this.waypointIndex++;
			}
			if (this.waypointIndex >= this.Waypoints.Length)
			{
				this.waypointIndex = 0;
			}
		}
		if (this.Waypoints.Length <= this.waypointIndex)
		{
			return;
		}
		this.destination = this.Waypoints[this.waypointIndex].position;
		Vector3 normalized = (this.destination - base.transform.position).normalized;
		float running = Mathf.Sin(Time.time + this.randRun);
		float speed = this.player.GetSpeed(running, 0f, 0f);
		Vector3 position = base.transform.position;
		float range = 1f;
		LayerMask mask = 1537286401;
		RaycastHit raycastHit;
		if (global::TransformUtil.GetGroundInfo(base.transform.position + normalized * speed * Time.deltaTime, out raycastHit, range, mask, this.player.transform))
		{
			position = raycastHit.point;
		}
		base.transform.position = position;
		Vector3 normalized2 = (new Vector3(this.destination.x, 0f, this.destination.z) - new Vector3(this.player.transform.position.x, 0f, this.player.transform.position.z)).normalized;
		this.player.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x04003015 RID: 12309
	public global::BasePlayer player;

	// Token: 0x04003016 RID: 12310
	public Transform[] Waypoints;

	// Token: 0x04003017 RID: 12311
	public bool moveRandomly;

	// Token: 0x04003018 RID: 12312
	public Vector3 destination = Vector3.zero;

	// Token: 0x04003019 RID: 12313
	public Vector3 lookPoint = Vector3.zero;

	// Token: 0x0400301A RID: 12314
	private int waypointIndex;

	// Token: 0x0400301B RID: 12315
	private float randRun;
}
