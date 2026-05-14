using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// Token: 0x02001106 RID: 4358
public class DragReceiver : MonoBehaviour
{
	// Token: 0x0400614E RID: 24910
	public global::DragReceiver.TriggerEvent onEndDrag;

	// Token: 0x02001107 RID: 4359
	[Serializable]
	public class TriggerEvent : UnityEvent<BaseEventData>
	{
	}
}
