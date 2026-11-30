# Vanish

## This plugin allows server staff members to vanish, becoming invisible to other players.
Use the `.vanish` (or `.v`) client command to toggle **Vanish**.
Use the `.supervanish` (or `.sv`) client command to toggle **Super Vanish**.
Running the same command again turns it off.

Vanish takes effect immediately, there is no need to reconnect.
Your vanish state is saved, so it stays on across reconnects and server restarts until you turn it off.

## Installation

This plugin requires [LabAPI](https://github.com/northwood-studios/LabAPI) (`Northwood.LabAPI` 1.1.7). LabAPI is included with the SCP: Secret Laboratory dedicated server, so you only need to install the plugin itself.

1. Download `VanishPlugin.dll` from the [releases page](https://github.com/D1GQ/VanishPlugin/releases).
2. Place it in your LabAPI `plugins` folder:
   - Linux: `/home/NAME/.config/SCP Secret Laboratory/LabAPI/plugins/`
   - Windows: `AppData\Roaming\SCP Secret Laboratory\LabAPI\plugins\`

   Inside `plugins`, use the `global` folder to load it on every server, or the folder named after your server port (for example `7777`) to load it on that server only.
3. Restart your server.
4. [Give your staff groups permission](#allow-a-group-to-use-the-commands) to use the commands.

A config file and `VanishData.json` are created automatically the first time the plugin loads.

## Harmony
This plugin uses 0Harmony v2.4.2 to patch the game.

> Harmony is bundled into the plugin dll, you do **not** need to install `0Harmony.dll` separately!

## Vanish modes

| Mode | Command | What it does |
|------|---------|--------------|
| **Vanish** | `.vanish` / `.v` | You become invisible to other players but still appear in the online player list. |
| **Super Vanish** | `.supervanish` / `.sv` | You become invisible **and** are hidden from the online player list. |

Vanished players can see other players in the same or a lower vanish mode, so a player in Vanish can see other players in Vanish, but not players in Super Vanish.
Northwood staff and players with global Remote Admin access can always see everyone.

## What happens while you are vanished

- You are moved to the **Tutorial** role and a hint is shown to remind you that you are vanished.
- You cannot take damage or die.
- Noclip is always allowed for you.
- You are ignored by round role assignment, so you will not take a spot from a regular player.
- SCP-096 and SCP-173 will not be affected by you.
- Your voice is muted for players who cannot see you (players in the same or a higher vanish mode can still hear you, and the voice is proximity based).
- You show up in the Remote Admin player list with a `[Vanish]` or `[SuperVanish]` tag so other staff can tell you apart.
- SCPs cannot use either command.

## Allow a group to use the commands

To allow a group to use the commands (such as moderators, admins, and any other staff group you may see fit).

Open your plugin `permissions.yml` file in<br>
Linux:`/home/NAME/.config/SCP Secret Laboratory/LabAPI/configs/`<br>
Windows: `AppData\Roaming\SCP Secret Laboratory\LabAPI\configs\`

Change and add what groups should have access to it<br>
Example:

```yaml
default:
  inherited_groups: []
  permissions: []
owner:
  inherited_groups:
    - admin
  permissions:
    - '*'
admin:
  inherited_groups:
    - moderator
  permissions:
    - d1gq.vanishplugin.supervanish
moderator:
  inherited_groups: []
  permissions:
    - d1gq.vanishplugin.vanish
```

| Permission | Command |
|------------|---------|
| `d1gq.vanishplugin.vanish` | `.vanish` / `.v` |
| `d1gq.vanishplugin.supervanish` | `.supervanish` / `.sv` |

Admin inherits permissions from Moderator and Owner inherits permissions from Admin.<br>
Add any other group that may be needed for your use case (Other staff roles, Content creators, etc.)

## Configuration

The plugin config lets you change the permission identifiers used by the commands.

```yaml
vanish_permission_identifier: d1gq.vanishplugin.vanish
super_vanish_permission_identifier: d1gq.vanishplugin.supervanish
```

If you change these, update your `permissions.yml` to match.

Vanish state is stored in `VanishData.json` in the plugin's config folder. It holds the user IDs of everyone currently in Vanish or Super Vanish.
