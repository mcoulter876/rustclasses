using System;
using UnityEngine;

// Token: 0x02000D8A RID: 3466
public class DungeonVolume : MonoBehaviour
{
	// Token: 0x06006090 RID: 24720 RVA: 0x00224180 File Offset: 0x00222380
	public OBB GetBounds(Vector3 position, Quaternion rotation)
	{
		position += rotation * (base.transform.localRotation * this.bounds.center + base.transform.localPosition);
		return new OBB(position, this.bounds.size, rotation * base.transform.localRotation);
	}

	// Token: 0x06006091 RID: 24721 RVA: 0x002241E8 File Offset: 0x002223E8
	public OBB GetBounds(Vector3 position, Quaternion rotation, Vector3 extrude)
	{
		position += rotation * (base.transform.localRotation * this.bounds.center + base.transform.localPosition);
		return new OBB(position, this.bounds.size + extrude, rotation * base.transform.localRotation);
	}

	// Token: 0x04004FBA RID: 20410
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
}
