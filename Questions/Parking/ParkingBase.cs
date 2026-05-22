namespace Interview.Questions.Parking;

public abstract class ParkingBase(int normalSpaces)
{
	protected int NormalSpaces = normalSpaces;
	protected int NormalSpacesOccupied;
	public abstract bool CanPark(Vehicle vehicle);
	public abstract bool Park(Vehicle vehicle);
}
