using System;
using Facepunch;
using UnityEngine;

// Token: 0x02001219 RID: 4633
public class UIPrefab : MonoBehaviour
{
	// Token: 0x06006DD9 RID: 28121 RVA: 0x002731A0 File Offset: 0x002713A0
	private void Awake()
	{
		if (this.prefabSource == null)
		{
			return;
		}
		if (this.createdGameObject != null)
		{
			return;
		}
		this.createdGameObject = Facepunch.Instantiate.GameObject(this.prefabSource, null);
		this.createdGameObject.name = this.prefabSource.name;
		this.createdGameObject.transform.SetParent(base.transform, false);
		this.createdGameObject.Identity(true);
	}

	// Token: 0x06006DDA RID: 28122 RVA: 0x00273218 File Offset: 0x00271418
	public void SetVisible(bool visible)
	{
		if (this.createdGameObject == null)
		{
			return;
		}
		if (this.createdGameObject.activeSelf == visible)
		{
			return;
		}
		this.createdGameObject.SetActive(visible);
	}

	// Token: 0x04006724 RID: 26404
	public GameObject prefabSource;

	// Token: 0x04006725 RID: 26405
	internal GameObject createdGameObject;
}
