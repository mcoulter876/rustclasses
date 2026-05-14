using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001089 RID: 4233
public class PhoneDialler : global::UIDialog
{
	// Token: 0x04005DDE RID: 24030
	public GameObject DialingRoot;

	// Token: 0x04005DDF RID: 24031
	public GameObject CallInProcessRoot;

	// Token: 0x04005DE0 RID: 24032
	public GameObject IncomingCallRoot;

	// Token: 0x04005DE1 RID: 24033
	public RustText ThisPhoneNumber;

	// Token: 0x04005DE2 RID: 24034
	public RustInput PhoneNameInput;

	// Token: 0x04005DE3 RID: 24035
	public RustText textDisplay;

	// Token: 0x04005DE4 RID: 24036
	public RustText CallTimeText;

	// Token: 0x04005DE5 RID: 24037
	public RustButton DefaultDialViewButton;

	// Token: 0x04005DE6 RID: 24038
	public RustText[] IncomingCallNumber;

	// Token: 0x04005DE7 RID: 24039
	public GameObject NumberDialRoot;

	// Token: 0x04005DE8 RID: 24040
	public GameObject PromptVoicemailRoot;

	// Token: 0x04005DE9 RID: 24041
	public RustButton ContactsButton;

	// Token: 0x04005DEA RID: 24042
	public RustText FailText;

	// Token: 0x04005DEB RID: 24043
	public global::NeedsCursor CursorController;

	// Token: 0x04005DEC RID: 24044
	public NeedsKeyboard KeyboardController;

	// Token: 0x04005DED RID: 24045
	public Translate.Phrase WrongNumberPhrase;

	// Token: 0x04005DEE RID: 24046
	public Translate.Phrase NetworkBusy;

	// Token: 0x04005DEF RID: 24047
	public Translate.Phrase Engaged;

	// Token: 0x04005DF0 RID: 24048
	public global::GameObjectRef DirectoryEntryPrefab;

	// Token: 0x04005DF1 RID: 24049
	public Transform DirectoryRoot;

	// Token: 0x04005DF2 RID: 24050
	public GameObject NoDirectoryRoot;

	// Token: 0x04005DF3 RID: 24051
	public RustButton DirectoryPageUp;

	// Token: 0x04005DF4 RID: 24052
	public RustButton DirectoryPageDown;

	// Token: 0x04005DF5 RID: 24053
	public Transform ContactsRoot;

	// Token: 0x04005DF6 RID: 24054
	public RustInput ContactsNameInput;

	// Token: 0x04005DF7 RID: 24055
	public RustInput ContactsNumberInput;

	// Token: 0x04005DF8 RID: 24056
	public GameObject NoContactsRoot;

	// Token: 0x04005DF9 RID: 24057
	public RustButton AddContactButton;

	// Token: 0x04005DFA RID: 24058
	public global::SoundDefinition DialToneSfx;

	// Token: 0x04005DFB RID: 24059
	public Button[] NumberButtons;

	// Token: 0x04005DFC RID: 24060
	public Translate.Phrase AnsweringMachine;

	// Token: 0x04005DFD RID: 24061
	public global::VoicemailDialog Voicemail;

	// Token: 0x04005DFE RID: 24062
	public GameObject VoicemailRoot;
}
