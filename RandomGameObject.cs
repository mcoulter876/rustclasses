using System;
using UnityEngine;

// Token: 0x020012EE RID: 4846
public class RandomGameObject : MonoBehaviour
{
	// Token: 0x060070FA RID: 28922 RVA: 0x0027F8E4 File Offset: 0x0027DAE4
	private void Awake()
	{
		this.EnableRandomObject();
	}

	// Token: 0x060070FB RID: 28923 RVA: 0x0027F8EC File Offset: 0x0027DAEC
	private void EnableRandomObject()
	{
		if (this.gameObjects.Length == 0)
		{
			return;
		}
		GameObject[] array = this.gameObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		this.gameObjects.GetRandom<GameObject>().SetActive(true);
	}

	// Token: 0x0400694B RID: 26955
	public GameObject[] gameObjects;
}
