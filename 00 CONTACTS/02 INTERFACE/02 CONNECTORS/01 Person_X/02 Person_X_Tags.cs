//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using MESSENGER		= CONTACTS.GLOBAL.TOOLS.Messenger;
//LOCAL:PERSON
using PERSON_ROW	= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT = CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
//LOCAL:TAGS
using XTAG_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Row;
using XTAG_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Select.ByPkPerson;
using XTAG_INSERT	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Insert.Person_X_Tag;
using XTAG_DELETE	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Delete.ByPkValue;
//LOCAL:TAGS
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAG.Row;
using TAG_SELECT	= CONTACTS.LOCAL.TERTIARY.TAG.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Tags : Form
	{
		#region DECLARATIONS
		private static MESSENGER _Messenger;
		private Dictionary<int, BASE_ROW> _TagRows;
		private Dictionary<int, BASE_ROW> _PersonXTags;

		private PERSON_ROW _PersonRow;
		private TAG_ROW _TagRow;
		private TagNodes _TagNodes;
		private TreeNode _SelectedNode;
		#endregion


		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags()
		{
			InitializeComponent();
			Person = new PERSON_SELECT.DefaultPerson().Execute;
			_TagNodes = new TagNodes( tvw_Tags, PkPerson );
			_Messenger = new MESSENGER( this.tbx_Messages );

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags( PERSON_ROW person_row )
		{
			InitializeComponent();
			Person = person_row;
			_TagNodes = new TagNodes( tvw_Tags, PkPerson );
			_Messenger = new MESSENGER( this.tbx_Messages );

			ReLoad();
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		private PERSON_ROW Person
		{
			get { return _PersonRow; }
			set
			{
				_PersonRow = value;
				DisplayPerson();
			}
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
		private Dictionary<int, BASE_ROW> PersonTags
		{
			get { return _PersonXTags; }
			set { _PersonXTags = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkPerson
		{
			get { return Person.PkPerson.Value; }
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
		private TAG_ROW TagRow
		{
			get { return _TagRow; }
			set { _TagRow = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private Dictionary<int, BASE_ROW> TagRows
		{
			get { return _TagRows; }
			set { _TagRows = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TreeView TagView
		{
			get { return tvw_Tags; }
		}
		#endregion


		#region DISPLAY TREE/PERSON
		//___________________________________________________________________________________________________________________________________________________
		private void ReLoad()
		{
			_TagNodes = new TagNodes( tvw_Tags, PkPerson );
			LoadTreeView();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView()
		{
			TagView.BeginUpdate();
			TagView.Nodes.Clear();

			Dictionary<int, BASE_ROW> tag_rows = new TAG_SELECT.AllTags().Execute;
			Dictionary<int, TagNode> node_map = _TagNodes.ConstructNodeMap();
			_TagNodes.ConstructTagNodes( tag_rows, node_map );
			_TagNodes.HighlitePersonTags();

			node_map[1].Expand();

			TagView.EndUpdate();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void DisplayPerson()
		{
			tbx_PkPerson.Text = PkPersonAsText;
			tbx_PersonName.Text = Person.NaturalName.AsIs;
		}
		#endregion


		#region INTERFACE INTERACTION
		//___________________________________________________________________________________________________________________________________________
		private void mnu_ConnectPersonXAddress_Click( object sender, EventArgs e )
		{
			if ( new XTAG_INSERT( PkPerson, PkTag ).Execute )
				_Messenger.Message = "CONNECT succeeded.";
			else
				_Messenger.Message = "CONNECT failed.";

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_DisconnectPersonXAddress_Click( object sender, EventArgs e )
		{
			if ( new XTAG_DELETE( PkPerson, PkTag ).Execute )
				_Messenger.Message = "DETTACH succeeded.";
			else
				_Messenger.Message = "DETTACH failed.";

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void btn_Close_Click( object sender, EventArgs e )
		{
			this.Close();
		}
		//___________________________________________________________________________________________________________________________________________
		private void tvw_Tags_AfterSelect( object sender, TreeViewEventArgs e )
		{
			TreeNode child_node;
			string separator = " > ";
			TAG_ROW tag_row;

			SelectedNode = tvw_Tags.SelectedNode;

			child_node = SelectedNode;
			TagRow = ( TAG_ROW )child_node.Tag;
			tag_row = TagRow;
			if ( tag_row.IsRootTag.Value )
				return;

			child_node = SelectedNode;
			string s = child_node.Text;
			do
			{
				child_node = child_node.Parent;
				s = child_node.Text + separator + s;

				tag_row = ( TAG_ROW )child_node.Tag;
			}
			while ( !tag_row.IsRootTag.Value );

			tbx_SelectedTag.Text = s;
		}
		#endregion
	}

	//+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
	//+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
	public class TagNodes 
	{
		#region DECLARATIONS
		private TreeView _TreeView;
		private TreeNode _RootNode;
		private TAG_ROW _TagRow;
		private Dictionary<int, BASE_ROW> _TagRows;
		private Dictionary<int, BASE_ROW> _PersonXTags;
		private Dictionary<int, TagNode> _NodeMap;
		#endregion


		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public TagNodes( TreeView tvw_tags, int pk_person )
		{
			_TreeView = tvw_tags;
			TagRows = new TAG_SELECT.AllTags().Execute;
			PersonXTags = new XTAG_SELECT( pk_person ).Execute;
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		private TreeNode RootNode
		{
			get { return _RootNode; }
			set { _RootNode = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TAG_ROW TagRow
		{
			get { return _TagRow; }
			set { _TagRow = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private Dictionary<int, BASE_ROW> TagRows
		{
			get { return _TagRows; }
			set { _TagRows = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private Dictionary<int, BASE_ROW> PersonXTags
		{
			get { return _PersonXTags; }
			set { _PersonXTags = value; }
		}
		#endregion


		#region DISPLAY TAGS
		//___________________________________________________________________________________________________________________________________________________
		public void HighlitePersonTags()
		{
			TagNode tag_node;

			foreach ( BASE_ROW base_row in _PersonXTags.Values )
			{
				XTAG_ROW xtag_row = ( XTAG_ROW )base_row;
				TreeNode tree_node = ( TreeNode )_NodeMap[xtag_row.FkTag.Value];

				do
				{
					tree_node.ForeColor = Color.Red;
					tree_node = tree_node.Parent;

				} while ( tree_node != null );
			}
		}
		//___________________________________________________________________________________________________________________________________________________
		public Dictionary<int, TagNode> ConstructNodeMap()
		{
			_NodeMap = new Dictionary<int, TagNode>( TagRows.Count() );

			foreach ( BASE_ROW base_row in TagRows.Values )
			{
				TagNode tag_node = new TagNode( ( TAG_ROW )base_row );
				_NodeMap[tag_node.Index] = tag_node;
			}

			return _NodeMap;
		}
		//___________________________________________________________________________________________________________________________________________________
		public TreeNode ConstructTagNodes( Dictionary<int, BASE_ROW> base_rows, Dictionary<int, TagNode> node_map )
		{
			TagNode parent_node;

			foreach ( BASE_ROW base_row in base_rows.Values )
			{
				TAG_ROW tag_row = ( TAG_ROW )base_row;

				int primary_key = tag_row.PkTag.Value;
				int parent_key = tag_row.FkParentTag.Value;

				TagNode tag_node = ( TagNode )node_map[primary_key];

				if ( tag_node.IsRootNode )
					_TreeView.Nodes.Add( tag_node );

				if ( node_map.TryGetValue( parent_key, out parent_node ) )
					parent_node.Nodes.Add( tag_node );
			}
			return RootNode;
		}
		#endregion
	}


	//+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
	//+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
	public class TagNode : TreeNode
	{
		private TAG_ROW _TagRow;
		private bool _Is_RootNode = false;
		private int _Index_RootNode = 1;

		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public TagNode( TAG_ROW tag_row ) : base( tag_row.TagText.AsIs )
		{
			TagRow = tag_row;

			base.Name = TagRow.PkTag.AsString;
			base.Tag = TagRow;

			IsRootNode = Index == _Index_RootNode;
		}
		//___________________________________________________________________________________________________________________________________________________
		public TAG_ROW TagRow
		{
			get { return _TagRow; }
			set { _TagRow = value; }
		}
		//___________________________________________________________________________________________________________________________________________________
		public int Index
		{
			get { return _TagRow.PkTag.Value; }
		}
		//___________________________________________________________________________________________________________________________________________________
		public bool IsRootNode
		{
			get { return _Is_RootNode; }
			set { _Is_RootNode = value; }
		}
		#endregion
	}
}
