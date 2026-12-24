//___________________________________________________________________________________________________________________________________________________
using FACTORS = CONTACTS.GLOBAL.TOOLS.ColumnFactors;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XTAG
{
	//___________________________________________________________________________________________________________________________________________
	public class Constants
	{
		public const int ColumnCount = 6;

		#region LISTS
		//_______________________________________________________________________________________________________________________________________
		public class OrdinalByName
		{
			public const int PkPerson_X_Tag		= 0;
			public const int FkPerson			= 1;
			public const int FkTag				= 2;
			public const int ExpandedTag		= 3;	
			public const int Note				= 4;
			public const int Selected			= 5;
		}
		//___________________________________________________________________________________________________________________________________		
		public static int[] OrdinalByValue =
		{
			0,	//PkPerson_X_Tag
			1,	//FkPerson
			2,	//FkTag
			3,	//ExpandedTag
			4,	//Note
			5	//Selected
		};
		//_______________________________________________________________________________________________________________________________________
		public static string[] Names =
		{
			"PkPerson_X_Tag",
			"FkPerson",
			"FkSuperTag",
			"StExpandedTag",
			"StNote",
			"IsSelected"
		};
		//___________________________________________________________________________________________________________________________________	
		public static string[] FieldNames =
		{
			"pk_Person_X_Tag",
			"fk_Person",
			"fk_Tag",
			"st_ExpandedTag",
			"st_Note",
			"is_Selected"
		};
		//_______________________________________________________________________________________________________________________________________
		public static string[] ParameterNames =
		{
			"@pk_person_x_tag",
			"@fk_person",
			"@fk_tag",
			"@st_expandedtag",
			"@st_note",
			"@is_selected"
		};
		//_______________________________________________________________________________________________________________________________________
		public static int[] FieldWidths =
		{
			4,		//PkPerson_X_Tag
			4,		//FkPerson
			4,		//FkSuperTag
			255,	//ExpandedTag
			100,	//Note
			1		//Selected
		};
		#endregion



		#region COLUMN FACTORS
		//_______________________________________________________________________________________________________________________________________
		public static FACTORS[] Factors =
		{
			new FACTORS(  0, FieldWidths[ 0], FieldNames[ 0], ParameterNames[ 0] ), //PkPerson_X_Tag
			new FACTORS(  1, FieldWidths[ 1], FieldNames[ 1], ParameterNames[ 1] ), //FkPerson
			new FACTORS(  2, FieldWidths[ 2], FieldNames[ 2], ParameterNames[ 2] ), //FkSuperTag
			new FACTORS(  3, FieldWidths[ 3], FieldNames[ 3], ParameterNames[ 3] ), //ExpandedTag
			new FACTORS(  4, FieldWidths[ 4], FieldNames[ 4], ParameterNames[ 4] ), //Note
			new FACTORS(  4, FieldWidths[ 4], FieldNames[ 4], ParameterNames[ 4] )  //Selected
		};
		#endregion
	}
}
