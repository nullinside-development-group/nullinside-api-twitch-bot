using Nullinside.Api.Common.Extensions;
using Nullinside.Api.Common.Twitch;
using Nullinside.Api.Model;
using Nullinside.Api.TwitchBot.Model;

using TwitchUserConfig = Nullinside.Api.Model.Ddl.TwitchUserConfig;

namespace Nullinside.Api.TwitchBot.ChatRules;

/// <summary>
///   Handles the add me on discord bots.
/// </summary>
public class Discord : AChatRule {
  private readonly string[] _knownPhrases = [
    "discord:",
    "my dc is",
    "add me",
    "add my",
    "add up",
    "adding me",
    "adding my",
    "adding up",
    "message me",
    "chat with me",
    "my discord username",
    "my username",
    "connect on discord",
    "hit me up",
    "d1sc0rd",
    "dis cord",
    "add. discord",
    "add me on discord",
    "add me on dis cord",
    "add him on discord",
    "connect on discord",
    "my discord handle",
    "my discord is",
    "discord user name is",
    "hit him up on discord",
    "add me on discord",
    "add me on dis-cord",
    "dis. cord",
    "disc0rd",
    "dls cord",
    "dis-cord",
    "discord me",
    "helps small streamers grow. if interested, add ",
    "grow their audience, and take their channels to the next level. if you're interested, add ",
    "d!sc....ord me",
    "let's connect on dscord, mine is",
    "i'd love to play with you sometime. send me a discord invite"
  ];

  /// <inheritdoc />
  public override bool ShouldRun(TwitchUserConfig config) {
    return config is { Enabled: true, BanKnownBots: true };
  }

  /// <inheritdoc />
  public override async Task<bool> Handle(string channelId, ITwitchApiProxy botProxy, TwitchChatMessage message,
    INullinsideContext db, CancellationToken stoppingToken = new()) {
    if (!message.IsFirstMessage) {
      return true;
    }

    // The number of spaces per message may chance, so normalize that and lowercase it for comparison.
    string normalized = string.Join(' ', message.Message.NormalizeToAscii().Replace('’', '\'').Split(" ").Where(s => !string.IsNullOrWhiteSpace(s)))
      .ToLowerInvariant();

    if (_knownPhrases.Any(phrase => normalized.Contains(phrase, StringComparison.InvariantCultureIgnoreCase))) {
      await BanAndLog(channelId, botProxy, new[] { (message.UserId, message.Username) },
        "[Bot] Spam (Discord Scammers)", db, stoppingToken).ConfigureAwait(false);
      return false;
    }

    return true;
  }
}
