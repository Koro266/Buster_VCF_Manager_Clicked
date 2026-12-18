//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_TABLE	= CONTACTS.GLOBAL.DATABASE.TABLE.BaseTable;
//LOCAL
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAGS.Row;
//using INSERT		= CONTACTS.LOCAL.TERTIARY.TAGS.Database.Insert.Device;
//using SELECT		= CONTACTS.LOCAL.TERTIARY.TAGS.Database.Select;
//using UNIQUE		= CONTACTS.LOCAL.TERTIARY.TAGS.Database.Select.Unique;
//using UPDATE		= CONTACTS.LOCAL.TERTIARY.TAGS.Database.Update.Device;
//using MAX_PK		= CONTACTS.LOCAL.TERTIARY.TAGS.Database.Count.MaxPk;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TAGS.DEVICE
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Table //: BASE_TABLE
	{
		#region DECLARATIONS
		#endregion


		#region CONSTRUCTION
		//___________________________________________________________________________________________________________________________________________
		public Table() //: base(  )
		{
		}
		#endregion

		/*
				#region SPECIFIC NAVIGATION
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns the default Device.
				/// </summary>
				public DEVICE_ROW DefaultDevice
				{
					get
					{
						base.CurrentRow = new SELECT.DefaultDevice().Execute;
						return ( DEVICE_ROW )CurrentRow;
					}
				}
				//___________________________________________________________________________________________________________________________________________
				public List<string> AllLocations
				{
					get { return new UNIQUE.DeviceLocations().Execute; }
				}
				//___________________________________________________________________________________________________________________________________________
				public List<string> AllTypes
				{
					get { return new UNIQUE.DeviceTypes().Execute; }
				}
				#endregion


				#region GENERIC NAVIGATION
				//___________________________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns the current Device.
				/// </summary>
				public DEVICE_ROW CurrentDevice
				{
					get { return ( DEVICE_ROW )base.CurrentRow; }
					set { base.CurrentRow = value; }
				}
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns the Device row addressed by CurrentKey.
				/// </summary>
				public DEVICE_ROW CurrentKeyDevice
				{
					get
					{
						DEVICE_ROW row = ( DEVICE_ROW )base.CurrentKeyRow;
						return ( row == null ) ? this.DefaultDevice : row;
					}
				}
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns the Device row addressed by CurrentIndex.
				/// </summary>
				public DEVICE_ROW CurrentIndexDevice
				{
					get
					{
						DEVICE_ROW row = ( DEVICE_ROW )base.CurrentIndexRow;
						return ( row == null ) ? this.DefaultDevice : row;
					}
				}
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns the Device row at index.
				/// </summary>
				public DEVICE_ROW DeviceByIndex( int index )
				{
					CurrentIndex = index;
					return CurrentDevice;
				}
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns the Device row by key.
				/// </summary>
				public DEVICE_ROW DeviceByKey( int key )
				{
					base.CurrentKey = key;
					return CurrentDevice;
				}
				#endregion


				#region INCREMENTAL NAVIGATION
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns first Device row (index = 0).
				/// </summary>
				public DEVICE_ROW FirstDevice
				{
					get { return ( DEVICE_ROW )base.FirstRow; }
				}
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Decrements CurrentIndex - 1 and retrieves DEVICE[index].
				/// </summary>
				public DEVICE_ROW PreviousDevice
				{
					get { return ( DEVICE_ROW )base.PreviousRow; }
				}
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Increments CurrentIndex + 1 and retrieves DEVICE[index].
				/// </summary>
				public DEVICE_ROW NextDevice
				{
					get { return ( DEVICE_ROW )base.NextRow; }
				}
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns last Device row (index = max_index).
				/// </summary>
				public DEVICE_ROW LastDevice
				{
					get { return ( DEVICE_ROW )base.LastRow; }
				}
				#endregion


				#region SQL
				//_______________________________________________________________________________________________________________________________________
				/// <summary>
				/// INSERTs device_row. If INSERT successful, adds row to AllDevices,
				/// sets CurrentIndex to that row, and returns true;
				/// otherwise does nothing, returns false.
				/// </summary>
				public bool InsertDevice( DEVICE_ROW device_row )
				{
					//Insert group into DB...
					int insert_result = new INSERT( device_row ).Execute;
					if ( insert_result > 1 )
					{
						//...get the new max PK...
						int key = new MAX_PK().Execute;

						//...retrieve the row that goes with the new max PK...
						DEVICE_ROW inserted_row = new SELECT.ByPkDevice( key ).Execute;

						//...add the new row to the base row collection...
						base.AppendRow( key, inserted_row );

						return true;
					}
					else
					{
						return false;
					}
				}
				//___________________________________________________________________________________________________________________________________________
				/// <summary>
				/// UPDATEs group_row.
				/// </summary>
				public bool UpdateDevice( DEVICE_ROW group_row )
				{
					return new UPDATE( group_row ).Execute;
				}
				#endregion
		*/
	}
}
