using MediatR;
using Microsoft.EntityFrameworkCore;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Application.Interfaces;
using PCComparator.Domain.Exceptions;

namespace PCComparator.Application.Features.Comparison.Commands.CompareEquipment;

public class CompareEquipmentCommandHandler : IRequestHandler<CompareEquipmentCommand, ComparisonResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IScoringService _scoringService;

    public CompareEquipmentCommandHandler(IApplicationDbContext context, IScoringService scoringService)
    {
        _context = context;
        _scoringService = scoringService;
    }

    public async Task<ComparisonResponse> Handle(CompareEquipmentCommand request, CancellationToken cancellationToken)
    {
        // Validate that IDs are different
        if (request.Equipment1Id == request.Equipment2Id)
        {
            throw new ValidationException("Equipment1Id", "Cannot compare equipment with itself.");
        }

        // Fetch both equipment
        var equipment1 = await _context.Equipment
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .FirstOrDefaultAsync(e => e.Id == request.Equipment1Id, cancellationToken);

        var equipment2 = await _context.Equipment
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .FirstOrDefaultAsync(e => e.Id == request.Equipment2Id, cancellationToken);

        if (equipment1 == null)
        {
            throw new NotFoundException($"Equipment with ID {request.Equipment1Id} not found.");
        }

        if (equipment2 == null)
        {
            throw new NotFoundException($"Equipment with ID {request.Equipment2Id} not found.");
        }

        // Calculate scores for equipment 1
        var eq1RamInGB = equipment1.GetRAMInGB();
        var eq1StorageInGB = equipment1.GetStorageInGB();
        var eq1WeightInKg = equipment1.GetWeightInKg();

        var eq1RamScore = _scoringService.CalculateRAMScore(eq1RamInGB);
        var eq1StorageScore = _scoringService.CalculateStorageScore(eq1StorageInGB, equipment1.StorageType);
        var eq1WeightScore = _scoringService.CalculateWeightScore(eq1WeightInKg);
        var eq1UsbScore = _scoringService.CalculateUSBScore(equipment1.USB2Count, equipment1.USB3Count, equipment1.USBCCount);
        var eq1PsuScore = _scoringService.CalculatePSUScore(equipment1.PSUWatts);
        var eq1OverallScore = _scoringService.CalculateOverallScore(eq1RamScore, eq1StorageScore, eq1WeightScore, eq1UsbScore, eq1PsuScore);

        // Calculate scores for equipment 2
        var eq2RamInGB = equipment2.GetRAMInGB();
        var eq2StorageInGB = equipment2.GetStorageInGB();
        var eq2WeightInKg = equipment2.GetWeightInKg();

        var eq2RamScore = _scoringService.CalculateRAMScore(eq2RamInGB);
        var eq2StorageScore = _scoringService.CalculateStorageScore(eq2StorageInGB, equipment2.StorageType);
        var eq2WeightScore = _scoringService.CalculateWeightScore(eq2WeightInKg);
        var eq2UsbScore = _scoringService.CalculateUSBScore(equipment2.USB2Count, equipment2.USB3Count, equipment2.USBCCount);
        var eq2PsuScore = _scoringService.CalculatePSUScore(equipment2.PSUWatts);
        var eq2OverallScore = _scoringService.CalculateOverallScore(eq2RamScore, eq2StorageScore, eq2WeightScore, eq2UsbScore, eq2PsuScore);

        // Build breakdown
        var breakdown = new ComparisonBreakdownResponse(
            RAM: new CategoryScoreResponse(
                Equipment1Score: eq1RamScore,
                Equipment2Score: eq2RamScore,
                Winner: DetermineWinner(eq1RamScore, eq2RamScore),
                Difference: BuildRAMDifference(eq1RamInGB, eq2RamInGB)
            ),
            Storage: new CategoryScoreResponse(
                Equipment1Score: eq1StorageScore,
                Equipment2Score: eq2StorageScore,
                Winner: DetermineWinner(eq1StorageScore, eq2StorageScore),
                Difference: BuildStorageDifference(eq1StorageInGB, eq2StorageInGB, equipment1.StorageType, equipment2.StorageType)
            ),
            Weight: new CategoryScoreResponse(
                Equipment1Score: eq1WeightScore,
                Equipment2Score: eq2WeightScore,
                Winner: DetermineWinner(eq1WeightScore, eq2WeightScore),
                Difference: BuildWeightDifference(eq1WeightInKg, eq2WeightInKg)
            ),
            USBPorts: new CategoryScoreResponse(
                Equipment1Score: eq1UsbScore,
                Equipment2Score: eq2UsbScore,
                Winner: DetermineWinner(eq1UsbScore, eq2UsbScore),
                Difference: BuildUSBDifference(equipment1, equipment2)
            ),
            PSU: new CategoryScoreResponse(
                Equipment1Score: eq1PsuScore,
                Equipment2Score: eq2PsuScore,
                Winner: DetermineWinner(eq1PsuScore, eq2PsuScore),
                Difference: BuildPSUDifference(equipment1.PSUWatts, equipment2.PSUWatts)
            )
        );

        // Determine overall winner
        var overallWinner = DetermineWinner(eq1OverallScore, eq2OverallScore);

        // Generate recommendation
        var recommendation = GenerateRecommendation(overallWinner, breakdown, equipment1, equipment2);

        return new ComparisonResponse(
            Equipment1Id: equipment1.Id,
            Equipment2Id: equipment2.Id,
            Breakdown: breakdown,
            OverallScores: new OverallScoresResponse(eq1OverallScore, eq2OverallScore),
            Winner: overallWinner,
            Recommendation: recommendation
        );
    }

    private int DetermineWinner(decimal score1, decimal score2)
    {
        if (Math.Abs(score1 - score2) < 0.01m) return 0; // Tie
        return score1 > score2 ? 1 : 2;
    }

    private string BuildRAMDifference(decimal ram1GB, decimal ram2GB)
    {
        var diff = ram2GB - ram1GB;
        if (Math.Abs(diff) < 0.01m) return "Equal";
        return diff > 0 ? $"+{diff:F0} GB" : $"{diff:F0} GB";
    }

    private string BuildStorageDifference(decimal storage1GB, decimal storage2GB, Domain.Enums.StorageType type1, Domain.Enums.StorageType type2)
    {
        var diff = storage2GB - storage1GB;
        var diffText = diff == 0 ? "Equal capacity" : (diff > 0 ? $"+{diff / 1024m:F1} TB" : $"{diff / 1024m:F1} TB");

        if (type1 != type2)
        {
            diffText += $", {type2} vs {type1}";
        }

        return diffText;
    }

    private string BuildWeightDifference(decimal weight1Kg, decimal weight2Kg)
    {
        var diff = weight2Kg - weight1Kg;
        if (Math.Abs(diff) < 0.01m) return "Equal";
        return diff > 0 ? $"+{diff:F1} kg (heavier)" : $"{Math.Abs(diff):F1} kg (lighter)";
    }

    private string BuildUSBDifference(Domain.Entities.Equipment eq1, Domain.Entities.Equipment eq2)
    {
        var diff2 = eq2.USB2Count - eq1.USB2Count;
        var diff3 = eq2.USB3Count - eq1.USB3Count;
        var diffC = eq2.USBCCount - eq1.USBCCount;

        if (diff2 == 0 && diff3 == 0 && diffC == 0) return "Equal";

        var parts = new List<string>();
        if (diffC != 0) parts.Add($"{(diffC > 0 ? "+" : "")}{diffC} USB-C");
        if (diff3 != 0) parts.Add($"{(diff3 > 0 ? "+" : "")}{diff3} USB 3.0");
        if (diff2 != 0) parts.Add($"{(diff2 > 0 ? "+" : "")}{diff2} USB 2.0");

        return string.Join(", ", parts);
    }

    private string BuildPSUDifference(int psu1, int psu2)
    {
        var diff = psu2 - psu1;
        if (diff == 0) return "Equal";
        return diff > 0 ? $"+{diff}W" : $"{diff}W";
    }

    private string GenerateRecommendation(int winner, ComparisonBreakdownResponse breakdown, Domain.Entities.Equipment eq1, Domain.Entities.Equipment eq2)
    {
        if (winner == 0)
        {
            return "Both equipment options are equally matched with similar overall performance.";
        }

        var winnerEq = winner == 1 ? eq1 : eq2;
        var winnerNum = winner;

        var strengths = new List<string>();

        if (breakdown.RAM.Winner == winnerNum)
            strengths.Add("more RAM");
        if (breakdown.Storage.Winner == winnerNum)
            strengths.Add($"larger {winnerEq.StorageType} storage");
        if (breakdown.Weight.Winner == winnerNum)
            strengths.Add("lighter weight");
        if (breakdown.USBPorts.Winner == winnerNum)
            strengths.Add("better port selection");
        if (breakdown.PSU.Winner == winnerNum)
            strengths.Add("higher PSU capacity");

        if (strengths.Count == 0)
        {
            return $"Equipment #{winnerNum} is slightly better overall.";
        }

        return $"Equipment #{winnerNum} is better overall with {string.Join(", ", strengths)}.";
    }
}
