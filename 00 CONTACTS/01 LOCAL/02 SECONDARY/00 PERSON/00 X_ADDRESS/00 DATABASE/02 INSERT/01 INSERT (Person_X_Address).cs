//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using CONTACTS.INTERFACE.CONNECTORS;
using ADDRESS_ROW			= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using DB_CONNECTION		= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnection;
//LOCAL
using PERSON_ROW			= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_X_ADDRESS	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//_______________________________________________________________________________________________________________________________________
		public class Insert
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// INSERTs TDF_Persons_X_Address row.
			/// </summary>
			public class Persons_X_Address : DB_CONNECTION
			{
				private const string sql_text =
				@"
					INSERT INTO
						TDF_Persons_X_Addresses
						(
							fk_Person,
							fk_Address
						)
						VALUES
						(
							= @fk_person,
							= @fk_address
						);	
				";
				//_______________________________________________________________________________________________________________________________
				public Persons_X_Address( int pk_person, int pk_address ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( new Column.FK_Person( pk_person ).DbParameter );
					base.DbCommand.Parameters.Add( new Column.FK_Address( pk_address ).DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns true if INSERT succeeds, false otherwise.
				/// </summary>
				public bool Execute
				{
					get
					{
						try
						{
							base.Connection.Open();
							base.DbCommand.ExecuteNonQuery();
							base.Connection.Close();
							return true;
						}
						catch ( Exception e )
						{
							Connection.Close();
							return false;
						}
					}
				}
			}
		}
	}
}
