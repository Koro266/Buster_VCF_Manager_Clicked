//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using CONTACTS.INTERFACE.CONNECTORS;
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAG.Row;
using TAG_SELECT	= CONTACTS.LOCAL.TERTIARY.TAG.Database.Select;
//INTERFACE
using TVW_CONTROL	= CONTACTS.INTERFACE.CONTROLS.TreeViewControl;
using TAG_NODE		= CONTACTS.INTERFACE.CONTROLS.TAG.TREEVIEW.TagNode;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.TAG.TREEVIEW
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class TreeViewTags : TVW_CONTROL
	{
		#region DECLARATIONS
		private Dictionary<int, BASE_ROW> _TagRows;
		#endregion


		#region CONSTRUCTOR
		//___________________________________________________________________________________________________________________________________________
		public TreeViewTags( TreeView tree_view ) : base( tree_view )
		{
			TagRows = new TAG_SELECT.AllTags().Execute;
			DisplayTags();
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Returns the TreeView control.
		/// </summary>
		private TreeView TagTreeView
		{
			get { return base.GetControl; }
		}
		//___________________________________________________________________________________________________________________________________________
		private Dictionary<int, BASE_ROW> TagRows
		{
			get { return _TagRows; }
			set { _TagRows = value; }
		}
		#endregion


		#region METHODS
		//___________________________________________________________________________________________________________________________________________
		protected void DisplayTags( )
		{
			TagTreeView.BeginUpdate();
			TagTreeView.Nodes.Clear();

			//Dictionary<int, TagNode> node_map = Tag_Nodes.ConstructNodeMap();
			//Tag_Nodes.ConstructTagNodes( tag_rows, node_map );
			//Tag_Nodes.AssociatePersonXTags();
			//Tag_Nodes.HighlitePersonTags();

			//node_map[1].TagTreeNode.Expand();

			TagTreeView.EndUpdate();

			//foreach ( BASE_ROW base_row in base_rows.Values )
			//{
			//	TAG_ROW tag_row = ( TAG_ROW )base_row;
			//}
		}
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
	}
}
