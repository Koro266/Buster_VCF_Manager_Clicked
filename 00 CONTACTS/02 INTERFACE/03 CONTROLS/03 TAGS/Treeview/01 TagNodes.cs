//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL:TAGS
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAG.Row;
using TAG_SELECT	= CONTACTS.LOCAL.TERTIARY.TAG.Database.Select;
//INTERFACE
using TAG_NODE		= CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG.TagNode;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG
{
	//___________________________________________________________________________________________________________________________________________________
	public class TagNodes
	{
		#region DECLARATIONS
		private TreeView _TreeView;
		private TAG_NODE _RootTag;
		private TAG_ROW _TagRow;

		private Dictionary<int, BASE_ROW> _TagRows;
		private Dictionary<int, TAG_NODE> _NodeMap;
		#endregion


		#region CONSTANTS
		private const int _RootNodeKey = 1;
		#endregion


		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public TagNodes( TreeView tvw_tags )
		{
			TagTreeView = tvw_tags;
			TagRows = new TAG_SELECT.AllTags().Execute;
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		public Dictionary<int, TAG_NODE> NodeMap
		{
			get { return _NodeMap; }
			private set { _NodeMap = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TreeView TagTreeView
		{
			get { return _TreeView; }
			set { _TreeView = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TreeNode RootNode
		{
			get { return RootTag.TagTreeNode; }
		}
		//___________________________________________________________________________________________________________________________________________
		private int RootNodeKey
		{
			get { return _RootNodeKey; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TAG_NODE RootTag
		{
			get { return _RootTag; }
			set { _RootTag = value; }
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
		#endregion


		#region BUILD TAG BACKGROUND
		//___________________________________________________________________________________________________________________________________________________
		public void DisplayTags()
		{
			NodeMap = ConstructNodeMap();
			ConstructTreeMap();
			RootNode.Expand();
		}
		//___________________________________________________________________________________________________________________________________________________
		private Dictionary<int, TagNode> ConstructNodeMap()
		{
			Dictionary<int, TAG_NODE> node_map = new Dictionary<int, TAG_NODE>( TagRows.Count() );

			foreach ( BASE_ROW base_row in TagRows.Values )
			{
				TAG_NODE tag_node = new TAG_NODE( ( TAG_ROW )base_row );
				node_map[tag_node.Index] = tag_node;
			}

			RootTag = node_map[RootNodeKey];

			return node_map;
		}
		//___________________________________________________________________________________________________________________________________________________
		private void ConstructTreeMap()
		{
			TAG_NODE parent_node;
			TAG_NODE tag_node;

			foreach ( BASE_ROW base_row in TagRows.Values )
			{
				TAG_ROW tag_row = ( TAG_ROW )base_row;

				int primary_key = tag_row.PkTag.Value;
				int parent_key = tag_row.FkParentTag.Value;

				tag_node = ( TAG_NODE )NodeMap[primary_key];

				if ( tag_node.IsRootNode )
				{
					TagTreeView.Nodes.Add( RootNode );
				}
				else
				{
					if ( NodeMap.TryGetValue( parent_key, out parent_node ) )
						parent_node.TagTreeNode.Nodes.Add( tag_node.TagTreeNode );
				}
			}
		}
		#endregion
	}
}
