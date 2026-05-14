using System;
using UnityEngine;

// Token: 0x020003FA RID: 1018
public class PlacementTest : MonoBehaviour
{
	// Token: 0x060036C8 RID: 14024 RVA: 0x00159B80 File Offset: 0x00157D80
	public Vector3 RandomHemisphereDirection(Vector3 input, float degreesOffset)
	{
		degreesOffset = Mathf.Clamp(degreesOffset / 180f, -180f, 180f);
		Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
		Vector3 b = new Vector3(insideUnitCircle.x * degreesOffset, UnityEngine.Random.Range(-1f, 1f) * degreesOffset, insideUnitCircle.y * degreesOffset);
		return (input + b).normalized;
	}

	// Token: 0x060036C9 RID: 14025 RVA: 0x00159BE4 File Offset: 0x00157DE4
	public Vector3 RandomCylinderPointAroundVector(Vector3 input, float distance, float minHeight = 0f, float maxHeight = 0f)
	{
		Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
		Vector3 normalized = new Vector3(insideUnitCircle.x, 0f, insideUnitCircle.y).normalized;
		return new Vector3(normalized.x * distance, UnityEngine.Random.Range(minHeight, maxHeight), normalized.z * distance);
	}

	// Token: 0x060036CA RID: 14026 RVA: 0x00159C34 File Offset: 0x00157E34
	public Vector3 ClampToHemisphere(Vector3 hemiInput, float degreesOffset, Vector3 inputVec)
	{
		degreesOffset = Mathf.Clamp(degreesOffset / 180f, -180f, 180f);
		Vector3 normalized = (hemiInput + Vector3.one * degreesOffset).normalized;
		Vector3 normalized2 = (hemiInput + Vector3.one * -degreesOffset).normalized;
		for (int i = 0; i < 3; i++)
		{
			inputVec[i] = Mathf.Clamp(inputVec[i], normalized2[i], normalized[i]);
		}
		return inputVec.normalized;
	}

	// Token: 0x060036CB RID: 14027 RVA: 0x00159CC8 File Offset: 0x00157EC8
	private void Update()
	{
		if (Time.realtimeSinceStartup < this.nextTest)
		{
			return;
		}
		this.nextTest = Time.realtimeSinceStartup + 0f;
		Vector3 position = this.RandomCylinderPointAroundVector(Vector3.up, 0.5f, 0.25f, 0.5f);
		position = base.transform.TransformPoint(position);
		this.testTransform.transform.position = position;
		if (this.testTransform != null && this.visualTest != null)
		{
			Vector3 position2 = base.transform.position;
			RaycastHit raycastHit;
			if (this.myMeshCollider.Raycast(new Ray(this.testTransform.position, (base.transform.position - this.testTransform.position).normalized), out raycastHit, 5f))
			{
				position2 = raycastHit.point;
			}
			else
			{
				Debug.LogError("Missed");
			}
			this.visualTest.transform.position = position2;
		}
	}

	// Token: 0x060036CC RID: 14028 RVA: 0x00159DC4 File Offset: 0x00157FC4
	public void OnDrawGizmos()
	{
	}

	// Token: 0x0400227A RID: 8826
	public MeshCollider myMeshCollider;

	// Token: 0x0400227B RID: 8827
	public Transform testTransform;

	// Token: 0x0400227C RID: 8828
	public Transform visualTest;

	// Token: 0x0400227D RID: 8829
	public float hemisphere = 45f;

	// Token: 0x0400227E RID: 8830
	public float clampTest = 45f;

	// Token: 0x0400227F RID: 8831
	public float testDist = 2f;

	// Token: 0x04002280 RID: 8832
	private float nextTest;
}
