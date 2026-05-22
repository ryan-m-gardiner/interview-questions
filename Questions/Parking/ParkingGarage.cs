namespace Interview.Questions.Parking;

public class ParkingGarage(int normalSpaces, int compactSpaces) : ParkingBase(normalSpaces)
{
	private readonly int _compactSpaces = compactSpaces;
	private int _compactSpacesOccupied;

	public override bool CanPark(Vehicle vehicle)
	{
		return vehicle is Car || vehicle is Motorcycle;
	}

	public override bool Park(Vehicle vehicle)
	{
		if(!CanPark(vehicle))
			return false;

		if(vehicle.IsCompactVehicle && _compactSpacesOccupied < _compactSpaces)
		{
			_compactSpacesOccupied++;
			return true;
		}

		if(NormalSpacesOccupied < NormalSpaces)
		{
			NormalSpacesOccupied++;
			return true;
		}

		return false;
	}
}