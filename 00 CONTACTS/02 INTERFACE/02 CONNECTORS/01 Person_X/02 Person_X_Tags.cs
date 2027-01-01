//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using CONTACTS.GLOBAL.TOOLS;
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using MESSENGER		= CONTACTS.GLOBAL.TOOLS.Messenger;
//LOCAL:PERSON
using PERSON_ROW	= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT = CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
//LOCAL:TAGS
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAG.Row;
//INTERFACE
using TVW_TAGS		= CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG.TreeViewTags;
using XTAG_DELETE	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Delete.ByPkValue;
using XTAG_INSERT	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Insert.Person_X_Tag;
//LOCAL:XTAGS
using XTAG_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Row;
using XTAG_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Select.ByPkPerson;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Tags : Form
	{
		#region DECLARATIONS
		private TVW_TAGS _TreeViewTags;
		private TAG_ROW _TagRow;
		private PERSON_ROW _PersonRow;
		private Dictionary<int, BASE_ROW> _XTagRows;
		private TreeNode _SelectedNode;
		private static MESSENGER _Messenger;
		#endregion


		#region CONSTANTS
		private string			FormHeaderText		= "Person_X_Tags Connector";
		private const string	InsertSucceeds		= "INSERT succeeded.";
		private const string	InsertFails			= "INSERT failed.";
		private const string	DeleteSucceeds		= "DELETE succeeded.";
		private const string	DeleteFails			= "DELETE failed.";
		private const string	DoubleBackSlash		= "\\";
		private const string	Separator			= " > ";
		private const string	TAGS				= "TAGS";
		private const string	NoTagNote			= "--";

		private const int		PkMale				= 41;
		private const int		PkFemale			= 42;
		private const int		PkConnected			= 22;
		private const int		PkBaptism			= 37;
		private const int		PkDeceased			= 90;
		#endregion


		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags()
		{
			InitializeComponent();
			InitialiseForm( new PERSON_SELECT.DefaultPerson().Execute );
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags( PERSON_ROW person_row )
		{
			InitializeComponent();
			InitialiseForm( person_row );
		}
		//___________________________________________________________________________________________________________________________________________
		private void InitialiseForm( PERSON_ROW person_row )
		{
			Person = person_row;
			this.Text = FormHeaderText;

			TreeViewTags = new TVW_TAGS( this.tvw_Tags );
			XTagRows = new XTAG_SELECT( Person.PkPerson.Value ).Execute;
			Messenger = new MESSENGER( this.tbx_Messages );

			ReLoad();
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		private PERSON_ROW Person
		{
			get { return _PersonRow; }
			set { _PersonRow = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkPerson
		{
			get { return Person.PkPerson.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TAG_ROW TagRow
		{
			get { return _TagRow; }
			set { _TagRow = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TAG_ROW SelectedTag
		{
			get { return _TagRow; }
			set
			{
				_TagRow = value;
				SelectedTagText = _TagRow.TagText.AsIs;
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private int SelectedPrimaryKey
		{
			get { return SelectedTag.PkTag.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TreeNode SelectedNode
		{
			get { return _SelectedNode; }
			set { _SelectedNode = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string SelectedTagText
		{
			set { tbx_SelectedTag.Text = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkTag
		{
			get { return TagRow.PkTag.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string PkPersonAsText
		{
			get { return Person.PkPerson.AsString; }
		}
		//___________________________________________________________________________________________________________________________________________
		private MESSENGER Messenger
		{
			get { return _Messenger; }
			set { _Messenger = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Returns the 'Tags' wrapper for the TreeView.
		/// </summary>
		private TVW_TAGS TreeViewTags
		{
			get { return _TreeViewTags; }
			set { _TreeViewTags = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Returns the underlying TreeView control.
		/// </summary>
		private TreeView TagView
		{
			get { return TreeViewTags.TreeViewControl; }
		}
		//___________________________________________________________________________________________________________________________________________
		private Dictionary<int, BASE_ROW> XTagRows
		{
			get { return _XTagRows; }
			set { _XTagRows = value; }
		}
		#endregion


		#region DISPLAY PERSON
		//___________________________________________________________________________________________________________________________________________________
		private void ReLoad()
		{
			DisplayPerson();
			RefreshPersonXTags();
			LoadTreeView();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void DisplayPerson()
		{
			tbx_PkPerson.Text = PkPersonAsText;
			tbx_PersonName.Text = Person.NaturalName.AsIs;
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView()
		{
			TreeViewTags.DisplayTags();
			//HighlitePersonTags();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void HighlitePersonTags()
		{
			TreeNode tree_node;
			XTAG_ROW xtag_row;

			foreach ( BASE_ROW base_row in XTagRows.Values )
			{
				xtag_row = ( XTAG_ROW )base_row;
				TreeNode[] matches = tvw_Tags.Nodes.Find( xtag_row.NodeName, true );
				tree_node = matches[0];
				do
				{
					tree_node.ForeColor = Color.Red;
					tree_node = tree_node.Parent;
				}
				while ( tree_node.Text != TAGS );

			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string GetPersonXTagNote( int fk_person, int fk_tag )
		{
			string retval = NoTagNote;

			foreach ( XTAG_ROW xtag_row in XTagRows.Values )
			{
				if ( xtag_row.FkTag.Value == fk_tag )
				{
					retval = xtag_row.X_TagNote.AsIs;
					break;
				}
			}

			return retval;
		}
		//___________________________________________________________________________________________________________________________________________
		public void RefreshPersonXTags()
		{
			XTagRows = new XTAG_SELECT( Person.PkPerson.Value ).Execute;
		}
		#endregion


		#region INTERFACE INTERACTION
		//___________________________________________________________________________________________________________________________________________
		private void mnu_ConnectPersonXTag_Click( object sender, EventArgs e )
		{
			if ( new XTAG_INSERT( PkPerson, PkTag ).Execute )
				Messenger.Message = InsertSucceeds;
			else
				Messenger.Message = InsertFails;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_DisconnectPersonXTag_Click( object sender, EventArgs e )
		{
			if ( new XTAG_DELETE( PkPerson, PkTag ).Execute )
				Messenger.Message = DeleteSucceeds;
			else
				Messenger.Message = DeleteFails;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void tvw_Tags_AfterSelect( object sender, TreeViewEventArgs e )
		{
			SelectedNode = tvw_Tags.SelectedNode;
			tbx_SelectedTag.Text = GetFullPathTagText();
			TagRow = ( TAG_ROW )SelectedNode.Tag;
			tbx_Notes.Text = GetPersonXTagNote( PkPerson, PkTag );
		}
		//___________________________________________________________________________________________________________________________________________
		private string GetFullPathTagText()
		{
			SelectedNode = tvw_Tags.SelectedNode;
			string s = SelectedNode.FullPath;
			return s.Replace( DoubleBackSlash, Separator );
		}
		//___________________________________________________________________________________________________________________________________________
		private void btn_Close_Click( object sender, EventArgs e )
		{
			this.Close();
		}
		#endregion


		#region DIRECT ACCESS
		//___________________________________________________________________________________________________________________________________________
		private void mnu_GenderMale_Click( object sender, EventArgs e )
		{
			if ( new XTAG_INSERT( PkPerson, PkMale ).Execute )
				Messenger.Message = InsertSucceeds;
			else
				Messenger.Message = InsertFails;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_GenderFemale_Click( object sender, EventArgs e )
		{
			if ( new XTAG_INSERT( PkPerson, PkFemale ).Execute )
				Messenger.Message = InsertSucceeds;
			else
				Messenger.Message = InsertFails;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_StTsConnection_Click( object sender, EventArgs e )
		{
			if ( new XTAG_INSERT( PkPerson, PkConnected ).Execute )
				Messenger.Message = InsertSucceeds;
			else
				Messenger.Message = InsertFails;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_StTs_BaptismRite_Click( object sender, EventArgs e )
		{
			if ( new XTAG_INSERT( PkPerson, PkBaptism ).Execute )
				Messenger.Message = InsertSucceeds;
			else
				Messenger.Message = InsertFails;

			ReLoad();

		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_Archive_Deceased_Click( object sender, EventArgs e )
		{
			if ( new XTAG_INSERT( PkPerson, PkDeceased ).Execute )
				Messenger.Message = InsertSucceeds;
			else
				Messenger.Message = InsertFails;

			ReLoad();
		}
		#endregion
	}
}
