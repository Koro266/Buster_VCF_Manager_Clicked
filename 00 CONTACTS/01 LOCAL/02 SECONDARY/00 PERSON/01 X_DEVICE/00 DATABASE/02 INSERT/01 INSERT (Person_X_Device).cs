//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using DB_CONNECTION		= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnection;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//_______________________________________________________________________________________________________________________________________
		public class Insert
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// INSERTs TDF_Persons_X_Devices row.
			/// </summary>
			public class Persons_X_Device : DB_CONNECTION
			{
				private const string sql_text =
				@"
					INSERT INTO
						TDF_Persons_X_Devices
						(
							fk_Person,
							fk_Device
						)
						VALUES
						(
							= @fk_person,
							= @fk_device
						);	
				";
				//_______________________________________________________________________________________________________________________________
				public Persons_X_Device( int fk_person, int fk_device ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( new Column.FK_Person( fk_person ).DbParameter );
					base.DbCommand.Parameters.Add( new Column.FK_Device( fk_device ).DbParameter );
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
