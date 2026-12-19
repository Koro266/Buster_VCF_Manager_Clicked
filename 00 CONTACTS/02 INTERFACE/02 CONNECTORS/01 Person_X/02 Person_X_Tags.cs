//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using System.Windows.Forms;
using BASE_ROW = CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL:DEVICE
using TAG_ROW = CONTACTS.LOCAL.TERTIARY.TAGS.Row;
using TAG_SELECT = CONTACTS.LOCAL.TERTIARY.TAGS.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Tags : Form
	{
		private Dictionary<int, TreeNode> _NodeMap;
		private TAG_ROW _TagRow;
		private TreeNode _TreeNode;
		private TreeNode _ParentNode;
		private TreeNode _CurrentNode;

		private TreeNode _RootNode;

		private Font _FontRootTag;
		private Font _FontAttachedTag;
		private Font _FontUnattachedTag;

		private Color _ColourAttachedTag = Color.FromArgb( 192, 0, 0 );
		private Color _ColourUnattachedTag = Color.FromArgb( 192, 0, 0 );

		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags()
		{
			InitializeComponent();

			_FontRootTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			_FontAttachedTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			_FontUnattachedTag = new Font( "Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point );

			LoadTreeView();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView()
		{
			tvw_Tags.BeginUpdate();
			tvw_Tags.Nodes.Clear();

			Dictionary<int, BASE_ROW> _TagRows = new TAG_SELECT.AllTags().Execute;

			_NodeMap = new Dictionary<int, TreeNode>( _TagRows.Count() );

			LoadTreeView_FirstPass( _TagRows );
			LoadTreeView_SecondPass( _TagRows );


			tvw_Tags.EndUpdate();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView_FirstPass( Dictionary<int, BASE_ROW> tag_rows )
		{
			foreach ( BASE_ROW tag_row in tag_rows.Values )
			{
				_TagRow = ( TAG_ROW )tag_row;

				_TreeNode = new TreeNode( _TagRow.TagText.AsIs );
				_TreeNode.Name = _TagRow.PkTag.AsString;
				_TreeNode.Tag = _TagRow;

				if ( _TagRow.PkTag.Value == 1 )
					RootNode = _TreeNode;

				_NodeMap[_TagRow.PkTag.Value] = _TreeNode;
			}
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView_SecondPass( Dictionary<int, BASE_ROW> tag_rows )
		{
			foreach ( BASE_ROW tag_row in tag_rows.Values )
			{
				_TagRow = ( TAG_ROW )tag_row;
				int primary_key = _TagRow.PkTag.Value;
				int parent_key = _TagRow.FkParentTag.Value;

				_CurrentNode = _NodeMap[primary_key];

				if ( parent_key == 0 || !_NodeMap.TryGetValue(parent_key, out _ParentNode ) )
				{
					tvw_Tags.Nodes.Add( _CurrentNode );
				}
				else 
				{
					_ParentNode.Nodes.Add( _CurrentNode );
				}
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private TreeNode RootNode
		{
			get { return _RootNode; }
			set
			{
				_RootNode = value;
				_RootNode.NodeFont = _FontRootTag;
				_RootNode.ForeColor = Color.Blue;
			}
		}	
	}
}
