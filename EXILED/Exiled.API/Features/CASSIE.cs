// -----------------------------------------------------------------------
// <copyright file="CASSIE.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Exiled.API.Enums;
    using Exiled.API.Features.Pools;

    using global::Cassie;
    using global::Cassie.Interpreters;

    using PlayerRoles;

    using PlayerStatsSystem;

    using Respawning.NamingRules;

    using CustomHandler = DamageHandlers.CustomDamageHandler;

    /// <summary>
    /// A set of tools to use in-game C.A.S.S.I.E.
    /// </summary>
    public static class CASSIE
    {
        /// <summary>
        /// Gets a value indicating whether C.A.S.S.I.E is currently announcing. Does not include decontamination or Alpha Warhead Messages.
        /// </summary>
        public static bool IsSpeaking => CassieAnnouncementDispatcher.AllAnnouncements.Count != 0;

        /// <summary>
        /// Gets a <see cref="IReadOnlyCollection{T}"/> of <see cref="CassieAnnouncementDispatcher.AllAnnouncements"/> objects that C.A.S.S.I.E recognizes.
        /// </summary>
        public static IReadOnlyCollection<CassieAnnouncement> VoiceLines => CassieAnnouncementDispatcher.AllAnnouncements;

        /// <summary>
        /// Reproduce a non-glitched C.A.S.S.I.E message.
        /// </summary>
        /// <param name="words">The message to be reproduced.</param>
        /// <param name="isSubtitles">Indicates whether C.A.S.S.I.E has to make subtitles.</param>
        /// <param name="playBackground">Indicates whether C.A.S.S.I.E has to play background sound.</param>
        /// <param name="makeNoise">Indicates whether C.A.S.S.I.E has to make noises during the message.</param>
        /// <returns><see langword="true"/> if C.A.S.S.I.E was successfully added to the playback queue, otherwise <see langword="false"/>.</returns>
        public static bool Message(string words, bool isSubtitles = true, bool playBackground = true, bool makeNoise = true) =>
            new CassieAnnouncement(new CassieTtsPayload(words, isSubtitles, playBackground), 0, makeNoise ? 1 : 0).AddToQueue();

        /// <summary>
        /// Reproduce a non-glitched C.A.S.S.I.E message with a possibility to custom the subtitles.
        /// </summary>
        /// <param name="words">The message to be reproduced.</param>
        /// <param name="customSubtitles">The custom subtitles should be show in the subtitles.</param>
        /// <param name="playBackground">Indicates whether C.A.S.S.I.E has to play background sound.</param>
        /// <param name="makeNoise">Indicates whether C.A.S.S.I.E has to make noises during the message.</param>
        /// <returns><see langword="true"/> if C.A.S.S.I.E was successfully added to the playback queue, otherwise <see langword="false"/>.</returns>
        public static bool Message(string words, string customSubtitles, bool playBackground = true, bool makeNoise = true) =>
            new CassieAnnouncement(new CassieTtsPayload(words, customSubtitles, playBackground), 0, makeNoise ? 1 : 0).AddToQueue();

        /// <summary>
        /// Reproduce a glitchy C.A.S.S.I.E announcement.
        /// </summary>
        /// <param name="words">The message to be reproduced.</param>
        /// <param name="glitchChance">The chance of placing a glitch between each word.</param>
        /// <param name="jamChance">The chance of jamming each word.</param>
        /// <param name="isSubtitles">Indicates whether C.A.S.S.I.E has to make subtitles.</param>
        /// <param name="playBackground">Indicates whether C.A.S.S.I.E has to play background sound.</param>
        /// <param name="makeNoise">Indicates whether C.A.S.S.I.E has to make noises during the message.</param>
        /// <returns><see langword="true"/> if C.A.S.S.I.E was successfully added to the playback queue, otherwise <see langword="false"/>.</returns>
        public static bool GlitchyMessage(string words, float glitchChance, float jamChance, bool isSubtitles = true, bool playBackground = true, bool makeNoise = true) =>
            new CassieAnnouncement(new CassieTtsPayload(CassieGlitchifier.Glitchify(words, glitchChance, jamChance), isSubtitles, playBackground), 0, makeNoise ? 1 : 0).AddToQueue();

        /// <summary>
        /// Calculates the duration of a C.A.S.S.I.E message.
        /// </summary>
        /// <param name="message">The message, which duration will be calculated.</param>
        /// <returns>Duration (in seconds) of specified message.</returns>
        public static float CalculateDuration(string message)
        {
            if (!CassieTtsAnnouncer.TryGetDatabase(out CassieLineDatabase cassieLineDatabase))
            {
                return 0;
            }

            float value = 0;
            string[] lines = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            CassiePlaybackModifiers modifiers = default(CassiePlaybackModifiers);
            StringBuilder builder = StringBuilderPool.Pool.Get();

            for (int i = 0; i < lines.Length; i++)
            {
                foreach (CassieInterpreter interpreter in CassieTtsAnnouncer.Interpreters)
                {
                    bool halt;
                    foreach (CassieInterpreter.Result result in interpreter.GetResults(cassieLineDatabase, ref modifiers, lines[i], builder, out halt))
                    {
                        value += (float)result.Modifiers.GetTimeUntilNextWord(result.Line);
                    }

                    if (halt)
                        break;
                }
            }

            return value;
        }

        /// <summary>
        /// Converts a <see cref="Team"/> into a Cassie-Readable <c>CONTAINMENTUNIT</c>.
        /// </summary>
        /// <param name="team"><see cref="Team"/>.</param>
        /// <param name="unitName">Unit Name.</param>
        /// <returns><see cref="string"/> Containment Unit text.</returns>
        public static string ConvertTeam(Team team, string unitName) => team switch
        {
            Team.FoundationForces when NamingRulesManager.TryGetNamingRule(team, out UnitNamingRule unitNamingRule) => "CONTAINMENTUNIT " + unitNamingRule.TranslateToCassie(unitName),
            Team.FoundationForces => "CONTAINMENTUNIT UNKNOWN",
            Team.ChaosInsurgency => "BY CHAOSINSURGENCY",
            Team.Scientists => "BY SCIENCE PERSONNEL",
            Team.ClassD => "BY CLASSD PERSONNEL",
            Team.Flamingos => "BY SCP 1 5 0 7",
            _ => "UNKNOWN",
        };

        /// <summary>
        /// Converts a number into a Cassie-Readable String.
        /// </summary>
        /// <param name="num">Number to convert.</param>
        /// <returns>A CASSIE-readable <see cref="string"/> representing the number.</returns>
        public static string ConvertNumber(int num)
        {
            if (!CassieTtsAnnouncer.TryGetDatabase(out CassieLineDatabase cassieLineDatabase))
                return string.Empty;

            NumberInterpreter numberInterpreter = (NumberInterpreter)CassieTtsAnnouncer.Interpreters.FirstOrDefault(x => x is NumberInterpreter);
            if (numberInterpreter == null)
                return string.Empty;

            CassiePlaybackModifiers cassiePlaybackModifiers = default;
            StringBuilder stringBuilder = new();
            numberInterpreter.GetResults(cassieLineDatabase, ref cassiePlaybackModifiers, num.ToString(), stringBuilder, out bool flag);
            return stringBuilder.ToString();
        }

        /// <summary>
        /// Announce a SCP Termination.
        /// </summary>
        /// <param name="scp">SCP to announce termination of.</param>
        /// <param name="info">HitInformation.</param>
        public static void ScpTermination(Player scp, DamageHandlerBase info)
            => CassieScpTerminationAnnouncement.AnnounceScpTermination(scp.ReferenceHub, info);

        /// <summary>
        /// Announces the termination of a custom SCP number.
        /// </summary>
        /// <param name="scpNumber">SCP number.</param>
        /// <param name="info">Hit Information.</param>
        public static void CustomScpTermination(string scpNumber, CustomHandler info)
        {
            if (info is null)
                throw new ArgumentNullException(nameof(info));

            string result = "SCP " + string.Join(" ", scpNumber.ToCharArray());

            if (info.Attacker is null)
            {
                result += info.Type switch
                {
                    DamageType.Warhead => " SUCCESSFULLY TERMINATED BY ALPHA WARHEAD",
                    DamageType.Decontamination => " LOST IN DECONTAMINATION SEQUENCE",
                    DamageType.Tesla => " SUCCESSFULLY TERMINATED BY AUTOMATIC SECURITY SYSTEM",
                    _ => " SUCCESSFULLY TERMINATED . TERMINATION CAUSE UNSPECIFIED",
                };
            }
            else
            {
                result += info.Attacker.Role.Team switch
                {
                    Team.SCPs => " TERMINATED BY SCP " + string.Join(" ", info.Attacker.Role.Name.Remove(0, 4).ToCharArray()),
                    Team.Flamingos => " TERMINATED BY SCP 1 5 0 7",
                    Team.OtherAlive or Team.Dead => " SUCCESSFULLY TERMINATED . TERMINATION CAUSE UNSPECIFIED",
                    _ => " CONTAINEDSUCCESSFULLY " + ConvertTeam(info.Attacker.Role.Team, info.Attacker.UnitName),
                };
            }

            float num = AlphaWarheadController.Detonated ? 3.5f : 1f;
            GlitchyMessage(result, UnityEngine.Random.Range(0.1f, 0.14f) * num, UnityEngine.Random.Range(0.07f, 0.08f) * num);
        }

        /// <summary>
        /// Announces the termination of a custom SCP number.
        /// </summary>
        /// <param name="scpNumber">SCP number.</param>
        /// <param name="terminationCause">Termination cause.</param>
        public static void CustomScpTermination(string scpNumber, string terminationCause)
        {
            float num = AlphaWarheadController.Detonated ? 3.5f : 1f;
            GlitchyMessage($"SCP {string.Join(" ", scpNumber.ToCharArray())} {terminationCause}", UnityEngine.Random.Range(0.1f, 0.14f) * num, UnityEngine.Random.Range(0.07f, 0.08f) * num);
        }

        /// <summary>
        /// Clears the C.A.S.S.I.E queue.
        /// </summary>
        public static void Clear() => CassieAnnouncementDispatcher.ClearAll();

        /// <summary>
        /// Gets a value indicating whether the given word is a valid C.A.S.S.I.E word.
        /// </summary>
        /// <param name="word">The word to check.</param>
        /// <returns><see langword="true"/> if the word is valid; otherwise, <see langword="false"/>.</returns>
        public static bool IsValid(string word) => CassieTtsAnnouncer.TryGetDatabase(out CassieLineDatabase cassieLineDatabase) && cassieLineDatabase.AllLines.Any(line => line.ApiName.ToUpper() == word.ToUpper());

        /// <summary>
        /// Gets a value indicating whether the given sentence is all valid C.A.S.S.I.E word.
        /// </summary>
        /// <param name="sentence">The sentence to check.</param>
        /// <returns><see langword="true"/> if the sentence is valid; otherwise, <see langword="false"/>.</returns>
        public static bool IsValidSentence(string sentence) => sentence.Split(' ').All(word => string.IsNullOrWhiteSpace(word) || IsValid(word));
    }
}