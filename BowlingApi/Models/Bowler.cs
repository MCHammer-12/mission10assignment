namespace BowlingApi.Models;

// Represents a bowler record from the BowlingLeague database
public record Bowler(
    string BowlerFirstName,
    string BowlerMiddleInit,
    string BowlerLastName,
    string TeamName,
    string BowlerAddress,
    string BowlerCity,
    string BowlerState,
    string BowlerZip,
    string BowlerPhoneNumber
);
