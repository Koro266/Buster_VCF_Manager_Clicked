//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using static CONTACTS.LOCAL.TERTIARY.TAG.Column;
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
using TAG_NODE		= CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG.TagNode;
using TAG_NODES		= CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG.TagNodes;
//LOCAL
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAG.Row;
using TAG_SELECT	= CONTACTS.LOCAL.TERTIARY.TAG.Database.Select;
//INTERFACE
using TVW_CONTROL	= CONTACTS.INTERFACE.CONTROLS.TreeViewControl;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class TreeViewTags : TVW_CONTROL
	{
		#region DECLARATIONS
		private TAG_NODES _TagNodes;
		#endregion


		#region CONSTRUCTOR
		//___________________________________________________________________________________________________________________________________________
		public TreeViewTags( TreeView tree_view)  : base( tree_view )
		{
			TagNodes = new TAG_NODES( TreeViewControl );
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		public TreeView TreeViewControl
		{
			get { return base.GetControl; }
		}
		//___________________________________________________________________________________________________________________________________________
		private TAG_NODES TagNodes
		{
			get { return _TagNodes; }
			set { _TagNodes = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		public void DisplayTags()
		{
			TreeViewControl.BeginUpdate();
			TreeViewControl.Nodes.Clear();

			TagNodes.DisplayTags();

			TreeViewControl.EndUpdate();
		}
		#endregion
	}
}
