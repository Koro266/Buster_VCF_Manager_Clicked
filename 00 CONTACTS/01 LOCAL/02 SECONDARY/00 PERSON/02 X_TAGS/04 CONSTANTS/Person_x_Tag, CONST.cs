//___________________________________________________________________________________________________________________________________________________
using FACTORS = CONTACTS.GLOBAL.TOOLS.ColumnFactors;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XTAG
{
	//___________________________________________________________________________________________________________________________________________
	public class Constants
	{
		public const int ColumnCount = 7;

		#region LISTS
		//_______________________________________________________________________________________________________________________________________
		public class OrdinalByName
		{
			public const int PkPerson_X_Tag		= 0;
			public const int FkPerson			= 1;
			public const int FkTag				= 2;
			public const int TagText			= 3;
			public const int TagNote			= 4;
			public const int X_TagNote			= 5;
			public const int RootTag			= 6;
		}
		//___________________________________________________________________________________________________________________________________		
		public static int[] OrdinalByValue =
		{
			0,	//PkPerson_X_Tag
			1,	//FkPerson
			2,	//FkTag
			3,	//TagText
			4,	//TagNote
			5,	//X_TagNote
			6	//RootTag
		};
		//_______________________________________________________________________________________________________________________________________
		public static string[] Names =
		{
			"PkPerson_X_Tag",
			"FkPerson",
			"FkTag",
			"TagText",
			"TagNote",
			"X_TagNote",
			"RootTag"
		};
		//___________________________________________________________________________________________________________________________________	
		public static string[] FieldNames =
		{
			"pk_Person_X_Tag",
			"fk_Person",
			"fk_Tag",
			"st_TagText",
			"st_Notes",
			"st_Notes",
			"is_RootTag"
		};
		//_______________________________________________________________________________________________________________________________________
		public static string[] ParameterNames =
		{
			"pk_person_x_tag",
			"fk_person",
			"fk_tag",
			"st_tagtext",
			"st_notes",
			"st_notes",
			"is_roottag"
		};
		//_______________________________________________________________________________________________________________________________________
		public static int[] FieldWidths =
		{
			4,		//PkPerson_X_Tag
			4,		//FkPerson
			4,		//FkTag
			255,	//TagText
			100,	//TagNote
			100,	//X_TagNote
			1		//RootTag
		};
		#endregion



		#region COLUMN FACTORS
		//_______________________________________________________________________________________________________________________________________
		public static FACTORS[] Factors =
		{
			new FACTORS(  0, FieldWidths[ 0], FieldNames[ 0], ParameterNames[ 0] ), //PkPerson_X_Tag
			new FACTORS(  1, FieldWidths[ 1], FieldNames[ 1], ParameterNames[ 1] ), //FkPerson
			new FACTORS(  2, FieldWidths[ 2], FieldNames[ 2], ParameterNames[ 2] ), //FkTag
			new FACTORS(  3, FieldWidths[ 3], FieldNames[ 3], ParameterNames[ 3] ), //TagText
			new FACTORS(  4, FieldWidths[ 4], FieldNames[ 4], ParameterNames[ 4] ), //TagNote
			new FACTORS(  5, FieldWidths[ 5], FieldNames[ 5], ParameterNames[ 5] ), //X_TagNote
			new FACTORS(  6, FieldWidths[ 6], FieldNames[ 6], ParameterNames[ 6] )  //RootTag
		};
		#endregion
	}
}
