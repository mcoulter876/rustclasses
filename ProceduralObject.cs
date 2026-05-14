using System;
using UnityEngine;

// Token: 0x02000E92 RID: 3730
public abstract class ProceduralObject : MonoBehaviour
{
	// Token: 0x06006484 RID: 25732 RVA: 0x00243634 File Offset: 0x00241834
	protected void Awake()
	{
		if (!(SingletonComponent<global::WorldSetup>.Instance == null))
		{
			if (SingletonComponent<global::WorldSetup>.Instance.ProceduralObjects == null)
			{
				Debug.LogError("WorldSetup.Instance.ProceduralObjects is null.", this);
				return;
			}
			SingletonComponent<global::WorldSetup>.Instance.ProceduralObjects.Add(this);
		}
	}

	// Token: 0x06006485 RID: 25733
	public abstract void Process();
}
