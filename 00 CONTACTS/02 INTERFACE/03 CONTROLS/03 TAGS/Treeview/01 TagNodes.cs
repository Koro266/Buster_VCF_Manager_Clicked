//___________________________________________________________________________________________________________________________________________________
//GLOBAL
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
using TAG_NODE		= CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG.TagNode;
using XTAG_DELETE	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Delete.ByPkValue;
using XTAG_INSERT	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Insert.Person_X_Tag;
//LOCAL:XTAGS
using XTAG_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Row;
using XTAG_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.Select.ByPkPerson;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG
{
	public class TagNodes
	{
		#region DECLARATIONS
		private TreeView _TreeView;
		private TreeNode _RootNode;
		private TAG_ROW _TagRow;

		private Dictionary<int, BASE_ROW> _TagRows;
		private Dictionary<int, BASE_ROW> _XTagRows;
		private Dictionary<int, TAG_NODE> _NodeMap;
		#endregion


		#region CONSTANTS
		private const string _NoTagNote = "--";
		#endregion


		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public TagNodes( TreeView tvw_tags, int pk_person )
		{
			TagTreeView = tvw_tags;
			TagRows = new TAG_SELECT.AllTags().Execute;
			XTagRows = new XTAG_SELECT( pk_person ).Execute;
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
		private TreeView TagTreeView
		{
			get { return _TreeView; }
			set { _TreeView = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TAG_ROW TagRow
		{
			get { return _TagRow; }
			set { _TagRow = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string NoTagNote
		{
			get { return _NoTagNote; }
		}
		//___________________________________________________________________________________________________________________________________________
		private Dictionary<int, TagNode> NodeMap
		{
			get { return _NodeMap; }
			set { _NodeMap = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private Dictionary<int, BASE_ROW> TagRows
		{
			get { return _TagRows; }
			set { _TagRows = value; }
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
		#endregion


		#region DISPLAY TAGS
		//___________________________________________________________________________________________________________________________________________________
		public Dictionary<int, TagNode> ConstructNodeMap()
		{
			_NodeMap = new Dictionary<int, TagNode>( TagRows.Count() );

			foreach ( BASE_ROW base_row in TagRows.Values )
			{
				TAG_NODE tag_node = new TAG_NODE( ( TAG_ROW )base_row );
				//_NodeMap[tag_node.Index] = tag_node;
			}

			return _NodeMap;
		}
		//___________________________________________________________________________________________________________________________________________________
		public void ConstructTagNodes( Dictionary<int, BASE_ROW> tag_rows, Dictionary<int, TAG_NODE> node_map )
		{
			TAG_NODE parent_node;
			TAG_NODE tag_node;

			foreach ( BASE_ROW base_row in TagRows.Values )
			{
				TAG_ROW tag_row = ( TAG_ROW )base_row;

				int primary_key = tag_row.PkTag.Value;
				int parent_key = tag_row.FkParentTag.Value;

				tag_node = ( TAG_NODE )NodeMap[primary_key];
				//tag_node.TagTreeNode = new TreeNode( tag_row.TagText.AsIs );

				if ( tag_node.IsRootNode )
				{
					RootNode = tag_node.TagTreeNode;
					TagTreeView.Nodes.Add( RootNode );
				}
				else
				{
					if ( NodeMap.TryGetValue( parent_key, out parent_node ) )
						parent_node.TagTreeNode.Nodes.Add( tag_node.TagTreeNode );
				}
			}
		}
		//___________________________________________________________________________________________________________________________________________________
		public void AssociatePersonXTags()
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
		//___________________________________________________________________________________________________________________________________________________
		public void HighlitePersonTags()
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
		#endregion
	}
}
