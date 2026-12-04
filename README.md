This mod compiles a bunch of fixes for Vanilla bugs, most of these come from RiskyMod.

Vanilla-Compatible, some tweaks are client-side, some are server-side. Check the config, all tweaks can be toggled!

## General Fixes

- Prismatic Trials are now available in modded. (No Leaderboards)
- Slayer damagetype (bonus to low health) now applies to procs.
- Bullet Attacks no longer can hit yourself.
- Disconnected players no longer count towards difficulty scaling.
- Lower chance of players having hidden names online.
- Removed main menu advertisement.
- Small holdouts always charge at full speed if 1 player is in the radius.
	- Affects Moon Escape and Void Fields.
	- Moon Pillars and Void Signals already have this behavior enabled.
- Fixed multiple Gold Shrines being able to spawn on the same stage.
- Drone Vendor no longer nullrefs on destroy.
- Fixed a nullref related to TrueKill.

## Item Fixes

- Focus Crystal no longer applies to self damage.
- Safer Spaces
	- Fixed item cooldown being calculated as if it has +1 stacks.
- Symbiotic Scorpion no longer procs on self damage.
- Charged Perforator now inherits crit instead of rerolling.
- Fixed Elusive Antler nullref.
- Fixed Longstanding Solitude nullref.

## Survivor Fixes

- Commando
	- Sabotage no longer loses projectiles at high attack speeds.
	
- Artificer
	- Primary projectiles no longer disappear at range.

- Bandit
	- Primaries now have a shot radius like most other bullet attacks in the game.
	- Knife hitbox no longer gets cancelled by other animations.
	
- Huntress
	- Flurry no longer loses arrows at high attack speeds.
	
- MUL-T
	- Fixed Nailgun ending burst not triggering when cancelled.
	- Nailgun shots now have a shot radius like most other bullet attacks in the game.
	
- Railgunner
	- Attacks no longer cancel Bungus.
	
- REX
	- Fixed errors related to utility skills.

## Artifact Fixes

- Enigma now removes all non-Enigma equipments from the drop pool at the start of a run.
- Vengeance Clones now have the same level as players.

## Enemy Fixes

- Artifact Reliquary
	- No longer affected by healing.

- Magma Worm
	- No longer dies to fall damage.
	
- Clay Dunestrider and Grandparent and Lynx Totem
	- Ghosts no longer teamkill players.

- Solus Invalidator death nullref fixed.
	
## Stage Fixes

- Commencement
	- Fixed Void team enemies not being killed at the start of Mithrix's bossfight.
	
- Planeterium
	- Players are immune during the intro cutscene.

## Installation
Place RiskyFixes.dll in /Risk of Rain 2/BepInEx/plugins/

## Credits

- Nuxlar
	- BulletFix
	- DetectionFix
	- WormCritFix
	- Rex Utility Crash Fix
	
- Goorahk
	- Charged Perforator crit inherit fix.