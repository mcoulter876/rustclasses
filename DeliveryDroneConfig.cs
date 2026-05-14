using System;
using UnityEngine;

// Token: 0x020003EA RID: 1002
[CreateAssetMenu(menuName = "Rust/Delivery Drone Config")]
public class DeliveryDroneConfig : global::BaseScriptableObject
{
	// Token: 0x06003695 RID: 13973 RVA: 0x0015917C File Offset: 0x0015737C
	public void FindDescentPoints(global::VendingMachine vendingMachine, float currentY, out Vector3 waitPosition, out Vector3 descendPosition)
	{
		float num = this.maxDistanceFromVendingMachine / 4f;
		for (int i = 0; i <= 4; i++)
		{
			Vector3 b = Vector3.forward * (num * (float)i);
			Vector3 vector = vendingMachine.transform.TransformPoint(this.vendingMachineOffset + b);
			Vector3 vector2 = vector + Vector3.up * this.testHeight;
			RaycastHit raycastHit;
			if (!Physics.BoxCast(vector2, this.halfExtents, Vector3.down, out raycastHit, vendingMachine.transform.rotation, this.testHeight, this.layerMask))
			{
				waitPosition = vector;
				descendPosition = vector2.WithY(currentY);
				return;
			}
			if (i == 4)
			{
				waitPosition = vector2 + Vector3.down * (raycastHit.distance - this.halfExtents.y * 2f);
				descendPosition = vector2.WithY(currentY);
				return;
			}
		}
		throw new Exception("Bug: FindDescentPoint didn't return a fallback value");
	}

	// Token: 0x06003696 RID: 13974 RVA: 0x00159280 File Offset: 0x00157480
	public bool IsVendingMachineAccessible(global::VendingMachine vendingMachine, Vector3 offset, out RaycastHit hitInfo)
	{
		Vector3 vector = vendingMachine.transform.TransformPoint(offset);
		return !Physics.BoxCast(vector + Vector3.up * this.testHeight, this.halfExtents, Vector3.down, out hitInfo, vendingMachine.transform.rotation, this.testHeight, this.layerMask) && vendingMachine.IsVisible(vector, 2f);
	}

	// Token: 0x0400222C RID: 8748
	public Vector3 vendingMachineOffset = new Vector3(0f, 1f, 1f);

	// Token: 0x0400222D RID: 8749
	public float maxDistanceFromVendingMachine = 1f;

	// Token: 0x0400222E RID: 8750
	public Vector3 halfExtents = new Vector3(0.5f, 0.5f, 0.5f);

	// Token: 0x0400222F RID: 8751
	public float testHeight = 200f;

	// Token: 0x04002230 RID: 8752
	public LayerMask layerMask = 161546496;
}
