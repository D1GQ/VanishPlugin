# Vanish

## This plugin allows server staff members to vanish, becoming invisible to other players.
Use the `.vanish` (or `.v`) client command to toggle **Vanish**.
Use the `.supervanish` (or `.sv`) client command to toggle **Super Vanish**.
Use the `.vanishreveal` (or `.vr`) client command to temporarily **reveal** yourself while staying in vanish.
Running the same command again turns it off.

Vanish takes effect immediately, there is no need to reconnect.
Your vanish state is saved, so it stays on across reconnects and server restarts until you turn it off.

## Installation

This plugin requires [LabAPI](https://github.com/northwood-studios/LabAPI) (`Northwood.LabAPI` 1.1.7). LabAPI is included with the SCP: Secret Laboratory dedicated server, so you only need to install the plugin itself.

1. Download a DLL from the [releases page](https://github.com/D1GQ/VanishPlugin/releases). Each release includes two builds, pick **one** (see [Harmony](#harmony) below):
   - `VanishPlugin.dll`: includes Harmony, so nothing else is needed. **Use this if you're unsure.**
   - `VanishPluginStandalone.dll`: the normal build without Harmony. Use it if Harmony is already installed on your server.
2. Place it in your LabAPI `plugins` folder:
   - Linux: `/home/NAME/.config/SCP Secret Laboratory/LabAPI/plugins/`
   - Windows: `AppData\Roaming\SCP Secret Laboratory\LabAPI\plugins\`

   Inside `plugins`, use the `global` folder to load it on every server, or the folder named after your server port (for example `7777`) to load it on that server only.
3. Restart your server.
4. [Give your staff groups permission](#allow-a-group-to-use-the-commands) to use the commands.

A config file and `VanishData.json` are created automatically the first time the plugin loads.

## Harmony
This plugin uses 0Harmony v2.2.2 to patch the game. Releases come in two builds:

| File | Harmony | When to use it |
|------|---------|----------------|
| `VanishPlugin.dll` | Included | Default choice. You do **not** need to install `0Harmony.dll` separately. |
| `VanishPluginStandalone.dll` | Not included | You already provide 0Harmony v2.4.2 yourself (for example, shared with other plugins). |

> Only install one of the two files. Having both in your `plugins` folder will load the plugin twice.

## Vanish modes

| Mode | Command | What it does |
|------|---------|--------------|
| **Vanish** | `.vanish` / `.v` | You become invisible to other players but still appear in the online player list. |
| **Super Vanish** | `.supervanish` / `.sv` | You become invisible **and** are hidden from the online player list. |

Vanished players can see other players in the same or a lower vanish mode, so a player in Vanish can see other players in Vanish, but not players in Super Vanish.
Northwood staff and players with global Remote Admin access can always see everyone.

## When in Vanish

- You are moved to the **Tutorial** role and a hint is shown to remind you that you are vanished.
- You cannot take damage or die.
- You have **infinite stamina**, so you can sprint without ever running out.
- Noclip is always allowed for you.
- You are ignored by round role assignment, so you will not take a spot from a regular player.
- SCP-096 and SCP-173 will not be affected by you.
- Your voice is muted for players who cannot see you (players in the same or a higher vanish mode can still hear you, and the voice is proximity based).
- You show up in the Remote Admin player list with a `[Vanish]` or `[SuperVanish]` tag so other staff can tell you apart.

## Vanish Reveal

Use `.vanishreveal` (or `.vr`) to temporarily show yourself to everyone without turning vanish off. Run it again to hide yourself once more.

While revealed, you:

- Become visible to all players.
- Can be heard by all players.
- You still cannot take damage or die, noclip is still allowed, you are still ignored by round role assignment, and SCP-096 and SCP-173 still ignore you.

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

`.vanishreveal` / `.vr` has no permission of its own. It is available to anyone with either permission above.

Admin inherits permissions from Moderator and Owner inherits permissions from Admin.<br>
Add any other group that may be needed for your use case (Other staff roles, Content creators, etc.)

## Configuration

The plugin config lets you change the permission identifiers and the command names and aliases.

```yaml
vanish_permission_identifier: d1gq.vanishplugin.vanish
super_vanish_permission_identifier: d1gq.vanishplugin.supervanish
vanish_command_aliases:
- vanish
- v
super_vanish_command_aliases:
- supervanish
- sv
vanish_reveal_command_aliases:
- vanishreveal
- vr
```

The first entry in each alias list is the command name and the rest are aliases. Commands are registered when the plugin loads, so reload the plugin or restart the server after changing them.

If you change the permission identifiers, update your `permissions.yml` to match.

Vanish state is stored in `VanishData.json` in the plugin's config folder. It holds the user IDs of everyone currently in Vanish or Super Vanish.
