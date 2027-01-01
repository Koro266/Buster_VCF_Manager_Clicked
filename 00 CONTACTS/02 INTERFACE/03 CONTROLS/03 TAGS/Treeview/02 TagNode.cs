//___________________________________________________________________________________________________________________________________________________
//LOCAL:TAGS
using TAG_ROW = CONTACTS.LOCAL.TERTIARY.TAG.Row;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.TREEVIEW.TAG
{
	//___________________________________________________________________________________________________________________________________________________
	public class TagNode
	{
		#region DECLARATIONS
		private TreeNode _TreeNode;
		private TAG_ROW _TagRow;
		private bool _IsRootNode = false;
		#endregion


		#region CONSTANTS
		private const int _RootPk = 1;
		#endregion


		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public TagNode( TAG_ROW tag_row )
		{
			_TagRow = tag_row;
			//_TreeNode = new TreeNode( TagRow.TagText.AsIs );
			_TreeNode = new TreeNode( PkDisplayed );
			_TreeNode.Name = TagRow.NodeName;
			_TreeNode.Tag = tag_row;
			_IsRootNode = tag_row.IsRootTag.Value;
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets the TagRow associated with this TagNode.
		/// </summary>
		public TAG_ROW TagRow
		{
			get { return _TagRow; }
		}
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets the PkTag of this TagNode (TagRow).
		/// </summary>
		public int Index
		{
			get { return _TagRow.PkTag.Value; }
		}
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		///Contrives a tag name by tag_name + the PK of the tag row.
		/// </summary>
		public string PkDisplayed
		{
			get { return TagRow.PkAttached; }
		}
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		///Contrives a tag name by 'NodeKey_' + the PK of the tag row.
		/// </summary>
		public string Name
		{
			get { return TagRow.NodeName; }
		}
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets the TreeNode associated with this TagNode.
		/// </summary>
		public TreeNode TagTreeNode
		{
			get { return _TreeNode; }
		}
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Returns true if this TagNode is the root node of the tag tree.
		/// </summary>
		public bool IsRootNode
		{
			get { return _IsRootNode; }
		}
		#endregion
	}
}
