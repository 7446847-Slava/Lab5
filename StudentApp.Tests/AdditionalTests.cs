using Xunit;
using StudentApp.BLL.Models;

public class AdditionalTests
{

    [Fact]
    public void FootballPlayer_Practice_WithBall_ReturnsSuccessMessage()
    {
        var player = new FootballPlayer { Name = "Andriy", HasBall = true };

        var result = player.Practice();

        Assert.Contains("веде м'яч", result);
    }

    [Fact]
    public void FootballPlayer_Practice_NoBall_ReturnsFailureMessage()
    {
        var player = new FootballPlayer { Name = "Andriy", HasBall = false };

        var result = player.Practice();

        Assert.Contains("немає м'яча", result);
    }


    [Fact]
    public void Lawyer_Practice_WithInternship_ReturnsSuccessMessage()
    {
        var lawyer = new Lawyer { Name = "Saul", HasInternship = true };

        var result = lawyer.Practice();

        Assert.Contains("виступає в суді", result);
    }

    [Fact]
    public void Lawyer_Practice_NoInternship_ReturnsFailureMessage()
    {
        var lawyer = new Lawyer { Name = "Saul", HasInternship = false };

        var result = lawyer.Practice();

        Assert.Contains("треба знайти стажування", result);
    }
}