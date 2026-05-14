using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02001112 RID: 4370
public class ItemIcon : global::BaseMonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, global::IDraggable, global::IPreInventoryChanged, global::IItemAmountChanged, global::IItemIconChanged
{
	// Token: 0x06006BD3 RID: 27603 RVA: 0x0026D608 File Offset: 0x0026B808
	public virtual void OnPointerClick(PointerEventData eventData)
	{
	}

	// Token: 0x06006BD4 RID: 27604 RVA: 0x0026D60C File Offset: 0x0026B80C
	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	// Token: 0x06006BD5 RID: 27605 RVA: 0x0026D610 File Offset: 0x0026B810
	public void OnPointerExit(PointerEventData eventData)
	{
	}

	// Token: 0x04006180 RID: 24960
	private Color backgroundColor;

	// Token: 0x04006181 RID: 24961
	public Color selectedBackgroundColor = new Color(0.12156863f, 0.41960785f, 0.627451f, 0.78431374f);

	// Token: 0x04006182 RID: 24962
	public float unoccupiedAlpha = 1f;

	// Token: 0x04006183 RID: 24963
	public Color unoccupiedColor;

	// Token: 0x04006184 RID: 24964
	public Color conditionFillColor = new Color(0.4509804f, 0.5529412f, 0.27058825f, 1f);

	// Token: 0x04006185 RID: 24965
	public Color refrigeratedConditionFillColor = new Color(0.12156863f, 0.5176471f, 0.627451f, 1f);

	// Token: 0x04006186 RID: 24966
	public global::ItemContainerSource containerSource;

	// Token: 0x04006187 RID: 24967
	public int slotOffset;

	// Token: 0x04006188 RID: 24968
	[Range(0f, 64f)]
	public int slot;

	// Token: 0x04006189 RID: 24969
	public bool setSlotFromSiblingIndex = true;

	// Token: 0x0400618A RID: 24970
	public GameObject slots;

	// Token: 0x0400618B RID: 24971
	public CanvasGroup iconContents;

	// Token: 0x0400618C RID: 24972
	public CanvasGroup canvasGroup;

	// Token: 0x0400618D RID: 24973
	public Image iconImage;

	// Token: 0x0400618E RID: 24974
	public Image underlayImage;

	// Token: 0x0400618F RID: 24975
	public Text amountText;

	// Token: 0x04006190 RID: 24976
	public Text hoverText;

	// Token: 0x04006191 RID: 24977
	public Image hoverOutline;

	// Token: 0x04006192 RID: 24978
	public Image cornerIcon;

	// Token: 0x04006193 RID: 24979
	public Image lockedImage;

	// Token: 0x04006194 RID: 24980
	public Image progressImage;

	// Token: 0x04006195 RID: 24981
	public Image backgroundImage;

	// Token: 0x04006196 RID: 24982
	public Image backgroundUnderlayImage;

	// Token: 0x04006197 RID: 24983
	public Image progressPanel;

	// Token: 0x04006198 RID: 24984
	public Sprite emptySlotBackgroundSprite;

	// Token: 0x04006199 RID: 24985
	public CanvasGroup conditionObject;

	// Token: 0x0400619A RID: 24986
	public Image conditionFill;

	// Token: 0x0400619B RID: 24987
	public Image maxConditionFill;

	// Token: 0x0400619C RID: 24988
	public GameObject lightEnabled;

	// Token: 0x0400619D RID: 24989
	public GameObject burstEnabled;

	// Token: 0x0400619E RID: 24990
	public global::AmmoIconIndicator ammoIconIndicator;

	// Token: 0x0400619F RID: 24991
	public bool allowSelection = true;

	// Token: 0x040061A0 RID: 24992
	public bool allowDropping = true;

	// Token: 0x040061A1 RID: 24993
	public bool allowMove = true;

	// Token: 0x040061A2 RID: 24994
	public bool showCountDropShadow;

	// Token: 0x040061A3 RID: 24995
	[NonSerialized]
	public global::Item item;

	// Token: 0x040061A4 RID: 24996
	[NonSerialized]
	public bool invalidSlot;

	// Token: 0x040061A5 RID: 24997
	public global::SoundDefinition hoverSound;
}
