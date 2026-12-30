//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG;
using System.Reflection.PortableExecutable;
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using MESSENGER		= CONTACTS.GLOBAL.TOOLS.Messenger;
//LOCAL:PERSON
using PERSON_ROW	= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT = CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
//LOCAL:TAGS
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAG.Row;
using TAG_SELECT	= CONTACTS.LOCAL.TERTIARY.TAG.Database.Select;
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

		private PERSON_ROW _PersonRow;
		private TAG_ROW _TagRow;

		//private TagNodes _TagNodes;
		private TreeNode _SelectedNode;

		private static MESSENGER _Messenger;
		#endregion


		#region CONSTANTS
		private const string ConnectSucceeds = "INSERT succeeded.";
		private const string ConnectFails = "INSERT failed.";
		private const string DisconnectSucceeds = "DELETE succeeded.";
		private const string DisconnectFails = "DELETE failed.";
		private const string DoubleBackSlash = "\\";
		private const string Separator = " > ";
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

			_TreeViewTags = new TVW_TAGS( this.tvw_Tags );
			_Messenger = new MESSENGER( this.tbx_Messages );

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
		}
		//___________________________________________________________________________________________________________________________________________
		private TreeView TagView
		{
			get { return TreeViewTags.TreeViewControl; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TVW_TAGS TreeViewTags
		{
			get { return _TreeViewTags; }
		}
		#endregion


		#region DISPLAY TREE/PERSON
		//___________________________________________________________________________________________________________________________________________________
		private void ReLoad()
		{
			DisplayPerson();
			LoadTreeView();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView()
		{
			TreeViewTags.DisplayTags();
			HighlitePersonTags();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void DisplayPerson()
		{
			tbx_PkPerson.Text = PkPersonAsText;
			tbx_PersonName.Text = Person.NaturalName.AsIs;
		}
		#endregion
		//___________________________________________________________________________________________________________________________________________________
		private void HighlitePersonTags()
		{
			TreeNode tree_node;
			XTAG_ROW xtag_row;
			TAG_NODE tag_node;

			foreach ( BASE_ROW base_row in XTagRows.Values )
			{
				xtag_row = ( XTAG_ROW )base_row;
				tag_node = ( TAG_NODE )_NodeMap[xtag_row.FkTag.Value];
				tree_node = tag_node.TagTreeNode;

				do
				{
					tree_node.ForeColor = Color.Red;
					tree_node = tree_node.Parent;
				}
				while ( tree_node.Text != "TAGS" );

			}
		}


		#region INTERFACE INTERACTION
		//___________________________________________________________________________________________________________________________________________
		private void mnu_ConnectPersonXTag_Click( object sender, EventArgs e )
		{
			string node_full_path = GetFullPathTagText();

			if ( new XTAG_INSERT( PkPerson, PkTag, node_full_path, "" ).Execute )
				Messenger.Message = ConnectSucceeds;
			else
				Messenger.Message = ConnectFails;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_DisconnectPersonXTag_Click( object sender, EventArgs e )
		{
			if ( new XTAG_DELETE( PkPerson, PkTag ).Execute )
				Messenger.Message = DisconnectSucceeds;
			else
				Messenger.Message = DisconnectFails;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void tvw_Tags_AfterSelect( object sender, TreeViewEventArgs e )
		{
			SelectedNode = tvw_Tags.SelectedNode;
			tbx_SelectedTag.Text = GetFullPathTagText();
			TagRow = ( TAG_ROW )SelectedNode.Tag;
			//tbx_Notes.Text = Tag_Nodes.GetPersonXTagNote( PkPerson, PkTag );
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
	}
}


/*
		//___________________________________________________________________________________________________________________________________________
		private string NoTagNote
		{
			get { return _NoTagNote; }
		}

		#region CONSTANTS
		private const string _NoTagNote = "--";
		#endregion
		//___________________________________________________________________________________________________________________________________________________
		private void AssociatePersonXTags()
		{
			XTAG_ROW xtag_row;
			TAG_NODE tag_node;

			foreach ( BASE_ROW base_row in XTagRows.Values )
			{
				xtag_row = ( XTAG_ROW )base_row;
				tag_node = ( TAG_NODE )NodeMap[xtag_row.FkTag.Value];
				//tag_node.X_TagRow = xtag_row;
			}
		}
 		//___________________________________________________________________________________________________________________________________________
		private Dictionary<int, BASE_ROW> XTagRows
		{
			get { return _XTagRows; }
			set { _XTagRows = value; }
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
		#region METHODS
		//___________________________________________________________________________________________________________________________________________________
		public Dictionary<int, TagNode> ConstructNodeMap()
		{
			//_NodeMap = new Dictionary<int, TagNode>( TagRows.Count() );

			//foreach ( BASE_ROW base_row in TagRows.Values )
			//{
			//	TagNode tag_node = new TagNode( ( TAG_ROW )base_row );
			//	_NodeMap[tag_node.Index] = tag_node;
			//}

			//return _NodeMap;
			return null;
		}
		#endregion

 */


