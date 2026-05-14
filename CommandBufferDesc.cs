using System;
using UnityEngine.Rendering;

// Token: 0x02000ED6 RID: 3798
public class CommandBufferDesc
{
	// Token: 0x170007D7 RID: 2007
	// (get) Token: 0x0600658F RID: 25999 RVA: 0x0024991C File Offset: 0x00247B1C
	// (set) Token: 0x06006590 RID: 26000 RVA: 0x00249924 File Offset: 0x00247B24
	public CameraEvent CameraEvent { get; private set; }

	// Token: 0x170007D8 RID: 2008
	// (get) Token: 0x06006591 RID: 26001 RVA: 0x00249930 File Offset: 0x00247B30
	// (set) Token: 0x06006592 RID: 26002 RVA: 0x00249938 File Offset: 0x00247B38
	public int OrderId { get; private set; }

	// Token: 0x170007D9 RID: 2009
	// (get) Token: 0x06006593 RID: 26003 RVA: 0x00249944 File Offset: 0x00247B44
	// (set) Token: 0x06006594 RID: 26004 RVA: 0x0024994C File Offset: 0x00247B4C
	public Action<CommandBuffer> FillDelegate { get; private set; }

	// Token: 0x06006595 RID: 26005 RVA: 0x00249958 File Offset: 0x00247B58
	public CommandBufferDesc(CameraEvent cameraEvent, int orderId, global::CommandBufferDesc.FillCommandBuffer fill)
	{
		this.CameraEvent = cameraEvent;
		this.OrderId = orderId;
		this.FillDelegate = new Action<CommandBuffer>(fill.Invoke);
	}

	// Token: 0x02000ED7 RID: 3799
	// (Invoke) Token: 0x06006597 RID: 26007
	public delegate void FillCommandBuffer(CommandBuffer cb);
}
