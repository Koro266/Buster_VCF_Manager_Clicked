//___________________________________________________________________________________________________________________________________________________
//SYSTEM
using TREE_NODE = System.Windows.Forms.TreeNode;
//GLOBAL
using BASE_ROW = CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS
{
	#region TREE_VIEW
	//_______________________________________________________________________________________________________________________________________________
	public class TreeViewControl : BaseControl<TreeView>
	{
		private TREE_NODE _RootNode;

		//___________________________________________________________________________________________________________________________________________
		public TreeViewControl( TreeView tree_view ) : base( tree_view )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		public TREE_NODE RootNode
		{
			get { return _RootNode; }
			set { _RootNode = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Creates a root TreeNode, 
		/// assigns base_row (derived type: TagRow) to the node's Tag property, 
		/// adds the root node the Nodes property of the TreeView.
		/// </summary>
		public TREE_NODE InitialiseRootNode( string root_node_text, BASE_ROW base_row )
		{
			RootNode = new TREE_NODE( root_node_text );
			RootNode.Tag = base_row;
			base.GetControl.Nodes.Add( RootNode );
			return RootNode;
		}
	}
	#endregion
}
