using System;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001933 RID: 6451
	[Serializable]
	public struct NotificationData
	{
		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x060093FC RID: 37884 RVA: 0x00349998 File Offset: 0x00347B98
		public bool HasLink
		{
			get
			{
				return !string.IsNullOrEmpty(this.NotificationLink);
			}
		}

		// Token: 0x060093FD RID: 37885 RVA: 0x003499A8 File Offset: 0x00347BA8
		public NotificationData(NotificationType type, string text, string link = "", bool isInternal = true, Translate.Phrase phrase = null, bool hasSeen = false, int? id = null, params object[] arguments)
		{
			this.NotificationType = type;
			this.NotificationText = text;
			this.NotificationLink = link;
			this.IsInternal = isInternal;
			this.Phrase = phrase;
			this.HasSeen = hasSeen;
			this.Id = id;
			this.PhraseArguments = arguments;
		}

		// Token: 0x060093FE RID: 37886 RVA: 0x003499E8 File Offset: 0x00347BE8
		public override bool Equals(object obj)
		{
			if (obj is NotificationData)
			{
				NotificationData notificationData = (NotificationData)obj;
				return this.NotificationText == notificationData.NotificationText && this.NotificationLink == notificationData.NotificationLink;
			}
			return false;
		}

		// Token: 0x060093FF RID: 37887 RVA: 0x00349A2C File Offset: 0x00347C2C
		public override int GetHashCode()
		{
			string notificationText = this.NotificationText;
			int num = (notificationText != null) ? notificationText.GetHashCode() : 0;
			string notificationLink = this.NotificationLink;
			return num + ((notificationLink != null) ? notificationLink.GetHashCode() : 0);
		}

		// Token: 0x04008DE3 RID: 36323
		public NotificationType NotificationType;

		// Token: 0x04008DE4 RID: 36324
		public string NotificationText;

		// Token: 0x04008DE5 RID: 36325
		public string NotificationLink;

		// Token: 0x04008DE6 RID: 36326
		public bool IsInternal;

		// Token: 0x04008DE7 RID: 36327
		public Translate.Phrase Phrase;

		// Token: 0x04008DE8 RID: 36328
		public bool HasSeen;

		// Token: 0x04008DE9 RID: 36329
		public int? Id;

		// Token: 0x04008DEA RID: 36330
		public object[] PhraseArguments;
	}
}
