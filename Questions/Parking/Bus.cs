using Interview.Questions.Parking;

// using wheels = 6 and passengers = 30 as an example here if there were a "standard" bus size.
public class Bus(string make, string model, decimal length, decimal weight) : Vehicle(make, model, 6, length, weight, 30)
{
}