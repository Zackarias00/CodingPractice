param (
    [Parameter(Mandatory = $true)]
    [string]$ProblemName
)

$corePath = "CodingPractice.Core/Problems"
$testPath = "CodingPractice.Tests"

$coreFile = "$corePath/$ProblemName.cs"
$testFile = "$testPath/${ProblemName}Tests.cs"

if (Test-Path $coreFile) {
    Write-Error "Problem '$ProblemName' already exists."
    exit 1
}

New-Item -ItemType Directory -Force -Path $corePath | Out-Null

@"
namespace CodingPractice.Core.Problems;

public class $ProblemName
{
    // TODO: Implement solution
}
"@ | Out-File $coreFile -Encoding utf8

@"
using CodingPractice.Core.Problems;

namespace CodingPractice.Tests;

public class ${ProblemName}Tests
{
    [Fact]
    public void Example_Test_Fails_Until_Implemented()
    {
        // Arrange
        // Act
        // Assert
        Assert.True(false);
    }
}
"@ | Out-File $testFile -Encoding utf8

Write-Host "Created problem '$ProblemName'"
Write-Host " - $coreFile"
Write-Host " - $testFile"
