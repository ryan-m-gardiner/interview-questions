namespace Interview.Questions.Parking;

public class ParkingLot(int normalSpaces) : ParkingBase(normalSpaces)
{
	public override bool CanPark(Vehicle vehicle) => true;

	public override bool Park(Vehicle vehicle)
	{
		if(CanPark(vehicle) && (NormalSpacesOccupied < NormalSpaces))
		{
			NormalSpacesOccupied++;
			return true;
		}
		return false;
	}
}