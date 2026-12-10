# Constance Difficulty Tweaker

Difficulty tweaks for Constance, ported on top of [ConstanceKit](https://github.com/constance-modding/ConstanceKit).
All options live on the journal **Mods** page, with French and English labels.

> **v2 is a breaking rewrite:** settings are no longer migrated from the legacy mod (v1).
> Defaults restore vanilla behaviour, except the legacy-parity entries documented under
> [Known behaviours](#known-behaviours).

## Features

| Setting | Category | Range | Default |
|---|---|---|---|
| Taken Damage Multiplier | General | 0 - 10 (step 0.1) | 1 |
| Dealt Damage Multiplier | General | 0 - 10 (step 0.1) | 1 |
| Health Potion/Vial Count | General | 0 - 5 (step 1) or *default* | default |
| Fill Vials on Meditation | General | None / Half / Full / Empty | None |
| Copycat Projectiles Count | Abilities | 1 - 16 (step 1) or *default* | default |
| Dash Through Penalty Disabled | Abilities | On / Off | On |
| Gravity Multiplier | Experimental | 0.1 - 5 (step 0.1) | 1 |

Notes:

- **Damage multipliers** are direction-aware: the *taken* multiplier only scales damage the
  player receives, the *dealt* multiplier only scales damage the player deals, including damage
  from player-owned projectiles and clones. Self-inflicted hits (e.g. Corruption paint) only
  ever get the *taken* multiplier.
- **Fill Vials on Meditation**: `None` (default) is a no-op (vanilla). `Half`/`Full` fill the
  vials to half or full and never lower the current fill. `Empty` reproduces the legacy drain
  (meditation empties the vials).
- **Copycat Projectiles Count**: *default* keeps the vanilla dash projectile count; setting a
  value regenerates the projectile ring evenly around the player.

## Known behaviours

Legacy-parity behaviours kept as-is for now; a decision on whether to change them is pending:

- **BossBalloon double spawn:** pogo balloons spawn twice per balloon boss throw (faithful to
  the legacy mod).
- **PuppetsCurse scope:** `Dash Through Penalty Disabled` (default On) disables the *whole*
  PuppetsCurse effect on cursed enemies, not only the dash-through penalty: the curse's
  Max Health x1.5, its curse flag and the enemy's outgoing damage x1.5 are skipped as well
  (faithful to the legacy mod).
- **Gravity Multiplier is inert:** exposed for UI parity with the legacy mod; nothing applies
  it (the legacy mod never did either).

## Changes from v1

- Damage multipliers are direction-aware, now including player-owned projectiles and clones;
  the legacy mod applied the *dealt* multiplier to every attack whose target was not the player.
- The Bullet Hell Juggler no longer fires 40 small curve projectiles per volley (vanilla 5
  restored). The legacy hack was removed in 2.0.0; it may come back as a setting.
- Meditation `None` no longer empties the vials; the legacy drain is now the explicit `Empty`
  option.
- Changing `Health Potion/Vial Count` preserves the current vial fill; the legacy mod fully
  refilled the vials on every setting change.
- Settings are not migrated from v1.

## Requirements

- Constance 1.1.0 or later
- [Constance Mod Manager](https://github.com/constance-modding/mod-manager) (recommended)
- ConstanceKit (installed automatically by the manager as a dependency)

## Install

Install the mod through the Constance Mod Manager, or drop the release zip contents into
`<game>/BepInEx/plugins/net.itsthesky.ConstanceDifficultyTweaker/`:

```
net.itsthesky.ConstanceDifficultyTweaker/
  manifest.json
  icon.png
  assets/icons/difficulty.png
  plugins/ConstanceDifficultyTweaker.dll
```

**Remove the legacy mod first:** delete `<game>/BepInEx/plugins/ConstanceDifficultyTweaker`
(the old v1 install) before installing this version. BepInEx skips v1 because of the shared
plugin id, but the stale folder stays on disk and is listed as an unindexed mod.

## Build

```powershell
dotnet build src/ConstanceDifficultyTweaker/ConstanceDifficultyTweaker.csproj
```

The build looks for the game at the standard Steam path; set the `ConstancePath` environment
variable or pass `-p:ConstancePath=...` if your install is elsewhere. A Debug build with a
local game install deploys the mod into the game's plugins folder automatically. Without a
local game install, the build uses the `Constance.GameLibs` reference package (CI path).

## Release

Push a `v*` tag matching `manifest.json` (`v2.0.0`); the `release.yml` workflow calls the org
reusable `package-mod.yml`, builds the zip and publishes the GitHub release. When bumping the
version, update `manifest.json`, `Directory.Build.props` `<Version>` and `Plugin.Version`
together.

## License

MIT. See [LICENSE](LICENSE).
