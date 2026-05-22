namespace Interview.Questions.Parking;

public abstract class Vehicle(string make, string model, int numberOfWheels, decimal length, decimal weight, int maxPassengers)
{
	public string Make { get; set; } = make;
	public string Model { get; set; } = model;
	public int NumberOfWheels { get; set; } = numberOfWheels;
	public decimal Length { get; set; } = length;
	public decimal Weight { get; set; } = weight;
	public int MaxPassengers { get; set; } = maxPassengers;
	public bool IsCompactVehicle => Weight < 1500;
}