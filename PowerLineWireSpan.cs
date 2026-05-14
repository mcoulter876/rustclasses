using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000DA1 RID: 3489
public class PowerLineWireSpan : MonoBehaviour
{
	// Token: 0x060060C1 RID: 24769 RVA: 0x00225160 File Offset: 0x00223360
	public void Init(global::PowerLineWire wire)
	{
		if (this.start && this.end)
		{
			this.WireLength = Vector3.Distance(this.start.position, this.end.position);
			for (int i = 0; i < this.connections.Count; i++)
			{
				Vector3 a = this.start.TransformPoint(this.connections[i].outOffset);
				Vector3 vector = this.end.TransformPoint(this.connections[i].inOffset);
				this.WireLength = (a - vector).magnitude;
				GameObject gameObject = this.wirePrefab.Instantiate(base.transform);
				gameObject.name = "WIRE";
				gameObject.transform.position = Vector3.Lerp(a, vector, 0.5f);
				gameObject.transform.LookAt(vector);
				gameObject.transform.localScale = new Vector3(1f, 1f, Vector3.Distance(a, vector));
				gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x04004FFD RID: 20477
	public global::GameObjectRef wirePrefab;

	// Token: 0x04004FFE RID: 20478
	public Transform start;

	// Token: 0x04004FFF RID: 20479
	public Transform end;

	// Token: 0x04005000 RID: 20480
	public float WireLength;

	// Token: 0x04005001 RID: 20481
	public List<global::PowerLineWireConnection> connections = new List<global::PowerLineWireConnection>();
}
