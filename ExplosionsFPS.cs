using System;
using UnityEngine;

// Token: 0x02001364 RID: 4964
public class ExplosionsFPS : MonoBehaviour
{
	// Token: 0x06007200 RID: 29184 RVA: 0x002840BC File Offset: 0x002822BC
	private void Awake()
	{
		this.guiStyleHeader.fontSize = 14;
		this.guiStyleHeader.normal.textColor = new Color(1f, 1f, 1f);
	}

	// Token: 0x06007201 RID: 29185 RVA: 0x002840F0 File Offset: 0x002822F0
	private void OnGUI()
	{
		GUI.Label(new Rect(0f, 0f, 30f, 30f), "FPS: " + ((int)this.fps).ToString(), this.guiStyleHeader);
	}

	// Token: 0x06007202 RID: 29186 RVA: 0x0028413C File Offset: 0x0028233C
	private void Update()
	{
		this.timeleft -= Time.deltaTime;
		this.frames++;
		if ((double)this.timeleft <= 0.0)
		{
			this.fps = (float)this.frames;
			this.timeleft = 1f;
			this.frames = 0;
		}
	}

	// Token: 0x04006B66 RID: 27494
	private readonly GUIStyle guiStyleHeader = new GUIStyle();

	// Token: 0x04006B67 RID: 27495
	private float timeleft;

	// Token: 0x04006B68 RID: 27496
	private float fps;

	// Token: 0x04006B69 RID: 27497
	private int frames;
}
