using System;
using UnityEngine;

// Token: 0x02000061 RID: 97
public class CargoMoveTest : FacepunchBehaviour
{
	// Token: 0x060001D5 RID: 469 RVA: 0x0000B36C File Offset: 0x0000956C
	private void Awake()
	{
		base.Invoke(new Action(this.FindInitialNode), 2f);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000B388 File Offset: 0x00009588
	public void FindInitialNode()
	{
		this.targetNodeIndex = this.GetClosestNodeToUs();
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000B398 File Offset: 0x00009598
	private void Update()
	{
		this.UpdateMovement();
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000B3A0 File Offset: 0x000095A0
	public void UpdateMovement()
	{
		if (global::TerrainMeta.Path.OceanPatrolFar == null || global::TerrainMeta.Path.OceanPatrolFar.Count == 0)
		{
			return;
		}
		if (this.targetNodeIndex == -1)
		{
			return;
		}
		Vector3 vector = global::TerrainMeta.Path.OceanPatrolFar[this.targetNodeIndex];
		Vector3 normalized = (vector - base.transform.position).normalized;
		float value = Vector3.Dot(base.transform.forward, normalized);
		float b = Mathf.InverseLerp(0.5f, 1f, value);
		float num = Vector3.Dot(base.transform.right, normalized);
		float num2 = 5f;
		float b2 = Mathf.InverseLerp(0.05f, 0.5f, Mathf.Abs(num));
		this.turnScale = Mathf.Lerp(this.turnScale, b2, Time.deltaTime * 0.2f);
		float num3 = (float)((num < 0f) ? -1 : 1);
		base.transform.Rotate(Vector3.up, num2 * Time.deltaTime * this.turnScale * num3, Space.World);
		this.currentThrottle = Mathf.Lerp(this.currentThrottle, b, Time.deltaTime * 0.2f);
		base.transform.position += base.transform.forward * 5f * Time.deltaTime * this.currentThrottle;
		if (Vector3.Distance(base.transform.position, vector) < 60f)
		{
			this.targetNodeIndex++;
			if (this.targetNodeIndex >= global::TerrainMeta.Path.OceanPatrolFar.Count)
			{
				this.targetNodeIndex = 0;
			}
		}
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000B554 File Offset: 0x00009754
	public int GetClosestNodeToUs()
	{
		int result = 0;
		float num = float.PositiveInfinity;
		for (int i = 0; i < global::TerrainMeta.Path.OceanPatrolFar.Count; i++)
		{
			Vector3 b = global::TerrainMeta.Path.OceanPatrolFar[i];
			float num2 = Vector3.Distance(base.transform.position, b);
			if (num2 < num)
			{
				result = i;
				num = num2;
			}
		}
		return result;
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000B5B4 File Offset: 0x000097B4
	public void OnDrawGizmosSelected()
	{
		if (global::TerrainMeta.Path.OceanPatrolFar != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(global::TerrainMeta.Path.OceanPatrolFar[this.targetNodeIndex], 10f);
			for (int i = 0; i < global::TerrainMeta.Path.OceanPatrolFar.Count; i++)
			{
				Vector3 vector = global::TerrainMeta.Path.OceanPatrolFar[i];
				Gizmos.color = Color.green;
				Gizmos.DrawSphere(vector, 3f);
				Vector3 to = (i + 1 == global::TerrainMeta.Path.OceanPatrolFar.Count) ? global::TerrainMeta.Path.OceanPatrolFar[0] : global::TerrainMeta.Path.OceanPatrolFar[i + 1];
				Gizmos.DrawLine(vector, to);
			}
		}
	}

	// Token: 0x040001E7 RID: 487
	public int targetNodeIndex = -1;

	// Token: 0x040001E8 RID: 488
	private float currentThrottle;

	// Token: 0x040001E9 RID: 489
	private float turnScale;
}
