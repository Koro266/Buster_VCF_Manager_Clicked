//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using System.Windows.Forms;
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using MESSENGER		= CONTACTS.GLOBAL.TOOLS.Messenger;
//LOCAL:PERSON
using PERSON_ROW	= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT = CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
//LOCAL:TAGS
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAG.Row;
using TAG_SELECT	= CONTACTS.LOCAL.TERTIARY.TAG.Database.Select;
//LOCAL:TAGS
using XTAG_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Row;
using XTAG_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Select.ByPkPerson;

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
		private Dictionary<int, BASE_ROW> _AttachedTags;

		private PERSON_ROW _PersonRow;
		private TAG_ROW _TagRow;
		private TagNodes _TagNodes;


		//private TreeNode _TreeNode;
		//private TreeNode _ParentNode;
		private TreeNode _SelectedNode;

		private bool is_Ready = false;

		private Font _FontRootTag;
		private Font _FontAttachedTag;
		private Font _FontUnattachedTag;

		private Color _ColourAttachedTag = Color.FromArgb( 192, 0, 0 );
		private Color _ColourUnattachedTag = Color.FromArgb( 192, 0, 0 );
		#endregion

		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags()
		{
			InitializeComponent();
			Person = new PERSON_SELECT.DefaultPerson().Execute;
			_TagNodes = new TagNodes( tvw_Tags, PkPerson );

			ReLoad();
			PersonTags = new XTAG_SELECT( PkPerson ).Execute;
			is_Ready = true;
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags( PERSON_ROW person_row )
		{
			InitializeComponent();
			Person = person_row;
			_TagNodes = new TagNodes( tvw_Tags, PkPerson );


			ReLoad();
			PersonTags = new XTAG_SELECT( PkPerson ).Execute;
			is_Ready = true;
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
		private TreeNode SelectedNode
		{
			get { return _SelectedNode; }
			set { _SelectedNode = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		//private TreeNode ParentNode
		//{
		//	get { return _ParentNode; }
		//	set { _ParentNode = value; }
		//}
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
			get { return _TagRow.PkTag.Value; }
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

			node_map[1].Expand();

			TagView.EndUpdate();
		}
		////___________________________________________________________________________________________________________________________________________________
		//private Dictionary<int, TagNode> LoadTreeView_FirstPass( Dictionary<int, BASE_ROW> base_rows)
		//{
		//	Dictionary<int, TagNode> node_map = new Dictionary<int, TagNode>( base_rows.Count() );

		//	foreach ( BASE_ROW base_row in base_rows.Values )
		//	{
		//		TagNode tag_node = new TagNode( ( TAG_ROW )base_row );
		//		node_map[tag_node.Index] = tag_node;
		//	}

		//	return node_map;
		//}
		//___________________________________________________________________________________________________________________________________________________
		//private void LoadTreeView_SecondPass( Dictionary<int, BASE_ROW> base_rows, Dictionary<int, TagNode> node_map )
		//{
		//	TagNode parent_node;

		//	foreach ( BASE_ROW base_row in base_rows.Values )
		//	{
		//		TAG_ROW tag_row = ( TAG_ROW )base_row;

		//		int primary_key = tag_row.PkTag.Value;
		//		int parent_key = tag_row.FkParentTag.Value;

		//		TagNode tag_node = (TagNode)node_map[primary_key];

		//		if ( tag_node.IsRootNode )
		//			tvw_Tags.Nodes.Add( tag_node );
				
		//		if ( node_map.TryGetValue( parent_key, out parent_node ) )
		//			parent_node.Nodes.Add( tag_node );
		//	}
		//}
		//___________________________________________________________________________________________________________________________________________________
		private void DisplayPerson()
		{
			tbx_PkPerson.Text = PkPersonAsText;
			tbx_PersonName.Text = Person.NaturalName.AsIs;
		}
		#endregion

		//___________________________________________________________________________________________________________________________________________
		private void btn_Close_Click( object sender, EventArgs e )
		{
			this.Close();
		}
		//___________________________________________________________________________________________________________________________________________
		private void tvw_Tags_NodeMouseClick( object sender, TreeNodeMouseClickEventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void tvw_Tags_AfterSelect( object sender, TreeViewEventArgs e )
		{
			SelectedNode = tvw_Tags.SelectedNode;
			if ( SelectedNode.Text == "TAGS" )
				return;

			TreeNode child_node = SelectedNode;
			string s = child_node.Text;
			do
			{
				child_node = child_node.Parent;
				s = child_node.Text + " > " + s;
			}
			while ( child_node.Text != "TAGS" );

			tbx_SelectedTag.Text = s;
		}
	}
	//___________________________________________________________________________________________________________________________________________________
	public class TagNodes 
	{
		#region DECLARATIONS
		private TreeView _TreeView;
		private TreeNode _RootNode;
		private TAG_ROW _TagRow;
		private Dictionary<int, BASE_ROW> _TagRows;
		private Dictionary<int, BASE_ROW> _PersonXTags;

		private Font _FontRootTag;
		private Font _FontAttachedTag;
		private Font _FontUnattachedTag;

		private Color _ColourAttachedTag = Color.FromArgb( 192, 0, 0 );
		private Color _ColourUnattachedTag = Color.FromArgb( 192, 0, 0 );
		#endregion


		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public TagNodes( TreeView tvw_tags, int pk_person )
		{
			_TreeView = tvw_tags;
			TagRows = new TAG_SELECT.AllTags().Execute;
			PersonXTags = new XTAG_SELECT( pk_person ).Execute;

			//_FontRootTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			//_FontAttachedTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			//_FontUnattachedTag = new Font( "Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point );
		}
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
		//___________________________________________________________________________________________________________________________________________________
		public Dictionary<int, TagNode> ConstructNodeMap()
		{
			Dictionary<int, TagNode> node_map = new Dictionary<int, TagNode>( TagRows.Count() );

			foreach ( BASE_ROW base_row in TagRows.Values )
			{
				TagNode tag_node = new TagNode( ( TAG_ROW )base_row );
				node_map[tag_node.Index] = tag_node;
			}

			return node_map;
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
	//___________________________________________________________________________________________________________________________________________________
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
