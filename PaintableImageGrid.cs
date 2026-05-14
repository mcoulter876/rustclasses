using System;
using UnityEngine.EventSystems;

// Token: 0x020011C0 RID: 4544
public class PaintableImageGrid : UIBehaviour, global::IServerFileReceiver
{
	// Token: 0x1700086C RID: 2156
	// (get) Token: 0x06006D1A RID: 27930 RVA: 0x00270E48 File Offset: 0x0026F048
	public int ImageNumberOffset
	{
		get
		{
			if (this.FogMode != global::BasePlayer.FogMode.Mainland)
			{
				return 16;
			}
			return 0;
		}
	}

	// Token: 0x04006556 RID: 25942
	public global::GameObjectRef templateImage;

	// Token: 0x04006557 RID: 25943
	public int cols = 4;

	// Token: 0x04006558 RID: 25944
	public int rows = 4;

	// Token: 0x04006559 RID: 25945
	public bool readOnly;

	// Token: 0x0400655A RID: 25946
	public global::BasePlayer.FogMode FogMode = global::BasePlayer.FogMode.Mainland;
}
