using SharedContract.MatchmakerLibs;

namespace SharedContract.OrchestratorData;

public record struct MatchCreateInfo(
    Guid MatchId,
    MatchProperty GameMode,
    long[] PlayerIds,
    int Port,
    string ServerIp
);