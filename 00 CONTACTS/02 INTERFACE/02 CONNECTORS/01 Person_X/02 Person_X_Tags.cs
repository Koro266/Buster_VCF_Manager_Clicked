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
		private Dictionary<int, TreeNode> _NodeMap;
		private Dictionary<int, BASE_ROW> _TagRows;
		private Dictionary<int, BASE_ROW> _PersonXTags;
		private Dictionary<int, BASE_ROW> _AttachedTags;

		private PERSON_ROW _PersonRow;
		private TAG_ROW _TagRow;

		private TreeNode _RootNode;
		private TreeNode _TreeNode;
		private TreeNode _ParentNode;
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

			_FontRootTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			_FontAttachedTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			_FontUnattachedTag = new Font( "Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point );

			ReLoad();
			PersonTags = new XTAG_SELECT( PkPerson ).Execute;
			is_Ready = true;
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags( PERSON_ROW person_row )
		{
			InitializeComponent();
			Person = person_row;

			_FontRootTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );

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
		private Dictionary<int, TreeNode> NodeMap
		{
			get { return _NodeMap; }
			set { _NodeMap = value; }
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

			TagRows = new TAG_SELECT.AllTags().Execute;
			NodeMap = new Dictionary<int, TreeNode>( TagRows.Count() );

			LoadTreeView_FirstPass( TagRows );
			LoadTreeView_SecondPass( TagRows );

			RootNode.Expand();

			TagView.EndUpdate();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView_FirstPass( Dictionary<int, BASE_ROW> tag_rows )
		{
			TreeNode tree_node;

			foreach ( BASE_ROW tag_row in tag_rows.Values )
			{
				TagRow = ( TAG_ROW )tag_row;

				tree_node = new TreeNode( TagRow.TagText.AsIs );
				tree_node.Name = TagRow.PkTag.AsString;
				tree_node.Tag = TagRow;

				if ( TagRow.PkTag.Value == 1 )
					RootNode = tree_node;

				_NodeMap[_TagRow.PkTag.Value] = tree_node;
			}
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView_SecondPass( Dictionary<int, BASE_ROW> tag_rows )
		{
			foreach ( BASE_ROW tag_row in tag_rows.Values )
			{
				TagRow = ( TAG_ROW )tag_row;
				int primary_key = TagRow.PkTag.Value;
				int parent_key = TagRow.FkParentTag.Value;

				SelectedNode = NodeMap[primary_key];

				if ( parent_key == 0 || !NodeMap.TryGetValue( parent_key, out _ParentNode ) )
				{
					tvw_Tags.Nodes.Add( _SelectedNode );
				}
				else
				{
					_ParentNode.Nodes.Add( _SelectedNode );
				}
			}
		}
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
				s = child_node.Text + " | " + s;
			}
			while ( child_node.Text != "TAGS" );

			tbx_SelectedTag.Text = s;

		}
	}
}
