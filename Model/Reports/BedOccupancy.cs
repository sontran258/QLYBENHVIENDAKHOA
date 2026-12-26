namespace Model;

public sealed record BedOccupancy(string Department, int WardId, string Ward, int ActiveBeds,
    int OccupiedBeds, int AvailableBeds, decimal? OccupancyPercent);
