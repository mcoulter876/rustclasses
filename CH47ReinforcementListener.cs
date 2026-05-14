using System;
using UnityEngine;

// Token: 0x02000983 RID: 2435
public class CH47ReinforcementListener : global::BaseEntity
{
	// Token: 0x06004F99 RID: 20377 RVA: 0x001CDE40 File Offset: 0x001CC040
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		if (msg == this.listenString)
		{
			this.Call();
		}
	}

	// Token: 0x06004F9A RID: 20378 RVA: 0x001CDE58 File Offset: 0x001CC058
	public void Call()
	{
		global::CH47ReinforcementListener.TryCall(this.heliPrefab.resourcePath, base.transform.position, this.startDist);
	}

	// Token: 0x06004F9B RID: 20379 RVA: 0x001CDE7C File Offset: 0x001CC07C
	public static bool TryCall(string resourcePath, Vector3 ourPos, float startDist)
	{
		global::CH47HelicopterAIController component = global::GameManager.server.CreateEntity(resourcePath, default(Vector3), default(Quaternion), true).GetComponent<global::CH47HelicopterAIController>();
		if (!component)
		{
			return false;
		}
		Vector3 size = global::TerrainMeta.Size;
		global::CH47LandingZone closest = global::CH47LandingZone.GetClosest(ourPos);
		if (closest == null)
		{
			return false;
		}
		Vector3 zero = Vector3.zero;
		zero.y = closest.transform.position.y;
		Vector3 a = Vector3Ex.Direction2D(closest.transform.position, zero);
		Vector3 position = closest.transform.position + a * startDist;
		position.y = closest.transform.position.y;
		component.transform.position = position;
		component.SetLandingTarget(closest.transform.position);
		component.Spawn();
		return true;
	}

	// Token: 0x04003D39 RID: 15673
	public string listenString;

	// Token: 0x04003D3A RID: 15674
	public global::GameObjectRef heliPrefab;

	// Token: 0x04003D3B RID: 15675
	public float startDist = 300f;
}
