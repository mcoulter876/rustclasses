using System;
using UnityEngine;

// Token: 0x020011DA RID: 4570
public class RandomObjectEnableOnEnable : MonoBehaviour
{
	// Token: 0x06006D46 RID: 27974 RVA: 0x00271948 File Offset: 0x0026FB48
	public void OnEnable()
	{
		this.objects[UnityEngine.Random.Range(0, this.objects.Length)].SetActive(true);
	}

	// Token: 0x04006612 RID: 26130
	public GameObject[] objects;
}
