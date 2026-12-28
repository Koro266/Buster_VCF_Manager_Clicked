//___________________________________________________________________________________________________________________________________________________
using FACTORS = CONTACTS.GLOBAL.TOOLS.ColumnFactors;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TERTIARY.TAG
{
	//___________________________________________________________________________________________________________________________________________
	public class Constants
	{
		public const int ColumnCount = 8;

		#region LISTS
		//_______________________________________________________________________________________________________________________________________
		public class OrdinalByName
		{
			public const int PkTag			=  0;
			public const int FkParentTag	=  1;
			public const int TagText		=  2;
			public const int Notes			=  3;
			public const int Selected		=  4;
			public const int RootTag		=  5;
			public const int RootChild		=  6;
			public const int DirectAccess	=  7;
		}
		//___________________________________________________________________________________________________________________________________	
		public static string[] FieldNames =	
		{
			"pk_Tag",
			"fk_ParentTag",
			"st_TagText",
			"st_Notes",
			"is_Selected",
			"is_RootTag",
			"is_RootChild",
			"is_DirectAccess"
		};	
		//_______________________________________________________________________________________________________________________________________
		public static string[] ParameterNames =
		{
			"@pk_tag",
			"@fk_parenttag",
			"@st_tagtext",
			"@st_notes",
			"@is_selected",
			"@is_roottag",
			"@is_rootchild",
			"@is_directaccess"

		};
		//_______________________________________________________________________________________________________________________________________
		public static int[] FieldWidths =
		{
			4,		//PkTag
			4,		//FkParentTag
			255,	//StTagText
			255,	//StNotes
			1,		//IsSelected
			1,		//IsRootTag
			1,		//IsRootChild
			1		//IsDirectAccess
		};
		#endregion


		#region COLUMN FACTORS
		//_______________________________________________________________________________________________________________________________________
		public static FACTORS[] Factors =
		{
			new FACTORS(  0, FieldWidths[ 0], FieldNames[ 0], ParameterNames[ 0] ), //PkTag
			new FACTORS(  1, FieldWidths[ 1], FieldNames[ 1], ParameterNames[ 1] ), //FkParentTag
			new FACTORS(  2, FieldWidths[ 2], FieldNames[ 2], ParameterNames[ 2] ), //StTagText
			new FACTORS(  3, FieldWidths[ 3], FieldNames[ 3], ParameterNames[ 3] ), //StNotes
			new FACTORS(  4, FieldWidths[ 4], FieldNames[ 4], ParameterNames[ 4] ), //IsSelected
			new FACTORS(  5, FieldWidths[ 5], FieldNames[ 5], ParameterNames[ 5] ), //IsRootTag
			new FACTORS(  6, FieldWidths[ 6], FieldNames[ 6], ParameterNames[ 6] ), //IsRootChild
			new FACTORS(  7, FieldWidths[ 7], FieldNames[ 7], ParameterNames[ 7] ), //IsDirectAccess
		};
		#endregion
	}
}
