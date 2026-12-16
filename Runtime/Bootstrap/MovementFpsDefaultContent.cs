using System;
using System.Collections.Generic;
using System.Linq;
using Deucarian.TemplateGameMovementFps.Content;
using Deucarian.Combat;
using Deucarian.RunUpgrades;
using Deucarian.TemplateGameMovementFps.Actors;
using Deucarian.TemplateGameMovementFps.Combat;
using Deucarian.TemplateGameMovementFps.Movement;
using Deucarian.TemplateGameMovementFps.Progression;
using Deucarian.TemplateGameMovementFps.Run;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Deucarian.TemplateGameMovementFps
{
    internal sealed class MovementFpsDefaultContent
    {
        internal CombatCatalog CombatCatalog { get; } = BasicMovementFpsGame.CreateCombatCatalog();
        internal MovementFpsPlayerDefinition Player { get; } = BasicMovementFpsGame.CreatePlayerDefinition();
        internal MovementFpsEnemyDefinition Enemy { get; }
        internal MovementFpsEnemyDefinition LeapingRunner { get; }
        internal MovementFpsEnemyDefinition BoneBulwark { get; }
        internal MovementFpsEnemyDefinition ChoirOgre { get; }
        internal MovementFpsWaveDefinition Wave { get; }
        internal MovementFpsGunDefinition RiftLauncher { get; }
        internal MovementFpsAutoPowerDefinition ChainBolt { get; }
        internal MovementFpsAutoPowerDefinition GroundRift { get; }
        internal IReadOnlyList<MovementFpsGunDefinition> StartingGuns { get; }
        internal IReadOnlyList<MovementFpsAutoPowerDefinition> StartingPowers { get; }

        internal MovementFpsDefaultContent() : this(BasicMovementFpsGame.CreateStartingLoadoutDefinition()) { }

        internal MovementFpsDefaultContent(MovementFpsStartingLoadoutDefinition loadout)
        {
            var library = BasicMovementFpsGame.CreateContentLibrary(loadout);
            var report = MovementFpsContentValidator.Validate(library);
            if (!report.IsValid)
                throw new ArgumentException(string.Join(Environment.NewLine, report.Errors), nameof(loadout));

            // Resolve once, in authored order. The player snapshots these definitions for every restart.
            var guns = library.Guns.ToDictionary(item => item.Id, StringComparer.Ordinal);
            var powers = library.Powers.ToDictionary(item => item.Id, StringComparer.Ordinal);
            StartingGuns = library.StartingLoadout.StartingGunIds.Select(id => guns[id]).ToArray();
            StartingPowers = library.StartingLoadout.StartingPowerIds.Select(id => powers[id]).ToArray();

            RiftLauncher = guns[BasicMovementFpsGame.RiftLauncherId];
            ChainBolt = powers[BasicMovementFpsGame.ChainBoltId];
            GroundRift = powers[BasicMovementFpsGame.GroundRiftId];
            Wave = library.Wave;
            var enemies = library.Enemies.ToDictionary(item => item.Id, StringComparer.Ordinal);
            Enemy = enemies[BasicMovementFpsGame.HuskThrallId];
            LeapingRunner = enemies[BasicMovementFpsGame.LeapingRunnerId];
            BoneBulwark = enemies[BasicMovementFpsGame.BoneBulwarkId];
            ChoirOgre = enemies[BasicMovementFpsGame.ChoirOgreId];
        }

        internal MovementFpsEnemyDefinition FindEnemy(string id)
        {
            if (Enemy.Id == id)
            {
                return Enemy;
            }

            if (LeapingRunner.Id == id)
            {
                return LeapingRunner;
            }

            if (BoneBulwark.Id == id)
            {
                return BoneBulwark;
            }

            if (ChoirOgre.Id == id)
            {
                return ChoirOgre;
            }

            return default;
        }
    }
}
