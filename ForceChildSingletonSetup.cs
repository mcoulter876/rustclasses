using System;
using UnityEngine;

// Token: 0x02001240 RID: 4672
public class ForceChildSingletonSetup : MonoBehaviour
{
	// Token: 0x06006E2C RID: 28204 RVA: 0x00273AD8 File Offset: 0x00271CD8
	[ComponentHelp("Any child objects of this object that contain SingletonComponents will be registered - even if they're not enabled")]
	private void Awake()
	{
		SingletonComponent[] componentsInChildren = base.GetComponentsInChildren<SingletonComponent>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SingletonSetup();
		}
	}
}
