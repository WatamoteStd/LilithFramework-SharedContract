using SharedContract.MatchmakerLibs;

namespace SharedContract.MatchmakerLibs;

public readonly record struct EnqueuePlayerMessage(long PlayerId, int MMR, MatchProperty Mode);