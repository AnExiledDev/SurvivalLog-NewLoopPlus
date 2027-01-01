# Changelog

## 0.13.2

- The end-of-day rewards page with Extra Pick's extra cards no longer makes the game redo work four times a second. Neither does the pause menu once you've opened the End Run dialog. Nothing looks different.

## 0.13.1

- Now in Spanish too. This is a machine translation. For Spanish you need Exiled's Toolkit 0.53.1 or later.

## 0.13.0

- New look for the Talents tab, to match the other new windows. Needs Exiled's Toolkit 0.51.0 or newer.
- Each reward in the list shows its whole description and what its first level costs.
- Searching the tab, picking a reward and choosing what it gives are much faster.
- Made for Survival Log 1.3.25706.

## 0.12.11

- Now in Korean, Japanese, Russian and French too. These are machine translations. They need Exiled's Toolkit 0.47.0 or later.
- Made for Survival Log 1.2.24806.

## 0.12.10

- Made for Survival Log 1.2.24510. Needs Exiled's Toolkit 0.41.0 or newer.
- With a community translation pack, the Talents tab shows the pack's words too: its name, buttons and labels, and the names of the effects New Loop Plus adds.
- Text the Talents tab writes from the numbers reads right at 1: "every 1 hour" in Morale while alone, "1 raw material" in Salvaged raw materials, and "1 point" in Minimum points a run pays. Survive a death's level line says "2 times per run" where it said "2x", and More drone trades says "+2 trades" where it said "+2". Text you wrote yourself doesn't change.
- The Talents tab says "To max level: 26 points", with a colon, and "1 point" when it is 1. The window where you pick what a reward gives is titled CHOOSE WHAT IT GIVES, like its button.
- In Chinese, the Chance, Less time, More power and More quality labels in the Talents tab use the same words as the game's effects, and the Minimum points a run pays text says what it tops a run up to.

## 0.12.9

- Made for Survival Log 1.2.24510. Needs Exiled's Toolkit 0.38.0 or newer.
- Interest, Safety Net and the End Run confirm dialog say "1 Planning Point" where they said "1 Planning Points".
- Scout's Notes says "1 trading post is marked" when it marks one.
- In the End Run confirm dialog, every number of 1,000 or more has a comma.

## 0.12.8

- Made for Survival Log 1.2.24510. Needs Exiled's Toolkit 0.33.0 or newer.
- If you play with a community translation pack, the names and descriptions of the rewards your talents file adds or changes now show. Before, you could see text keys in their place.

## 0.12.7

- In a save that keeps the Autumn rules, the loop rewards from the talents file show again. The game now lists only the rewards autumn had there.
- Drone Pilot and Trade Routes give extra trades again. They stopped working with the game update. Each trade drone gets the extra trades.
- Hardened Defenses does the same as the game's new Fortified, so it is left off the list wherever Fortified is offered. If you already have some of it, it stays.
- Fortified gets two more levels in the talents file, up to 50% less bite damage, switched off like the other extra levels. An existing talents file doesn't get them, so add them in the Talents tab or delete the file to get every default back.
- Hoarding Habit's extra levels now give more food in winter saves too. Before, they gave no more than level 5.
- Encumbrance, Clearance, Interior Decorator, Quick Fortification and Cold-Resistant Constitution use the game's new wording, and Encumbrance's extra levels show the right weight.
- Old Friend is now called Trusty Robot, since the game added a different reward called Old Friend.
- A reward in your talents file that still matches an older default now gets the new default at the next game start. Rewards you changed are left alone, and the file from before is kept as NewLoopPlus.Talents.json.before-update.
- Made for Survival Log 1.2.24330.

## 0.12.6

- Made for Survival Log 1.2.24311.
- The game now runs Trapcraft, Greenhouse and Waste Heat in every mode, so the mod no longer adds them outside endless. With the old version, Trapcraft would have counted twice.
- A material Tinkerer gives back is now soaked if the one used was soaked.

## 0.12.5

- Muscle Memory keeps the skill levels for each save on its own, so a run in one save no longer changes what another save's next run starts with.
- The mod now checks the game's tables only when a setting changes, a run starts or loads, or the game saves. It used to check every second.
- Made for Survival Log 1.1.21671.

## 0.12.4

- If a game update breaks the loan, exposure or travel time rewards, the mod now logs it and the game carries on as if the reward were not there.
- Made for Survival Log 1.1.21671.

## 0.12.3

- Talents tab: every effect the game's rewards use has a name now, with boxes that say what each number does.
- Talents tab: when you pick an effect for WHAT IT GIVES, its page shows the card text of up to three game rewards that use it, with the numbers for each level.
- Talents tab: if a game update adds an effect with no name yet, its boxes are numbered from 1. A number shows as a percent when the game's card writes it as one.
- Talents tab: HOW IT READS for an effect with no name shows "Number 1: -30%" instead of "Number 0 0.3".
- Talents tab: the drone foraging and diesel generator effects are listed once. Before, each one was in the list twice.
- Needs Exiled's Toolkit 0.30.0 or newer.
- Made for Survival Log 1.1.21271.

## 0.12.2

- Mod Manager's Conflicts tab can now see what New Loop Plus changes in the game, like the loop rewards from the talents file and the Planning Points a run pays, so it can show when another mod changes the same things.
- New `UninstallPrep` setting, off at first. Turn it on before you remove the mod and load a run: every loop reward level the game doesn't have comes off, and you get back the Planning Points it cost.
- Fixed: a new level from the talents file could take the row of a survival plan. That talent is now skipped, and the log says why.
- The Talents tab no longer lists survival plans.
- The first save from the Talents tab keeps the file as it was in `NewLoopPlus.Talents.json.bak`, and later saves leave that copy alone.
- Made for Survival Log 1.1.21271.

## 0.12.1

- A reward you have not changed shows each of its levels, with what it costs and what it does. Click a level to see its card.
- Fixed: the Talents tab had the first of all rewards open next to an empty list of your changes.
- Now needs Exiled's Toolkit 0.27.0 or newer.
- Made for Survival Log 1.1.21271.

## 0.12.0

- The Talents tab has a search box that finds rewards by name or description. Press Enter to open the first match, Up and Down to move through the matches, and Esc to clear it.
- Each reward in the list shows its description under its name.
- The list and the editor fit the window, so the page no longer scrolls as a whole.
- SAVE lights up when you have changes that are not saved yet, as soon as you start typing.
- Fixed: after you typed a number, the next click did nothing, so clicking SAVE right away did not save.
- Fixed: Tab after typing a number lost the cursor. It moves to the next box now.
- A new or copied reward scrolls into view in the list, and the editor starts at the top when you open another reward.
- The CHANGED view says so when you have not changed anything yet, with a button to show all rewards.
- Now needs Exiled's Toolkit 0.26.0 or newer.
- Made for Survival Log 1.1.21271.

## 0.11.4

- The Talents tab now uses the reward editor in Exiled's Toolkit, the same one More Rewards uses. It works as before.
- Now needs Exiled's Toolkit 0.24.0 or newer.
- Made for Survival Log 1.1.21271.

## 0.11.3

- Clearer wording in the log and in the Talents tab.
- Made for Survival Log 1.1.20719.

## 0.11.2

- Clearer wording in the settings, on screen and in the Talents tab.
- Made for Survival Log 1.1.20719.

## 0.11.1

- Now needs Exiled's Toolkit 0.20.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.11.0

- Two new loop rewards for Wind Power's turbines, switched off like the other new rewards: Wind Engineer (15 / 30 / 45% more power) and Wind Tuning (5% to 50% more over ten levels, adds to Wind Engineer). They need Wind Power 0.9.3 or newer. Without it, they are left out of the game.
- With Wind Power installed, the Talents tab offers "Better wind turbines" as an effect for a new reward.
- A new install gets them in its talents file. If you already have a talents file, it stays as it is, so add them with the Talents tab or delete the file to get every default back.
- Made for Survival Log 1.1.20719.

## 0.10.3

- Now uses Exiled's Toolkit for its shared parts, so it needs Exiled's Toolkit 0.19.0 or newer.
- Made for Survival Log 1.1.20719.

## 0.10.2

- The End Run button is now placed by Exiled's Toolkit, along with every other mod's menu buttons, so the pause menu stays on screen however many mods add buttons to it. It sits below the other mods' buttons, right above Restart and Save & Exit.
- Exiled's Toolkit 0.14.0 or newer is now required.
- Made for Survival Log 1.1.20151.

## 0.10.1

- New Loop Plus's messages now show as Exiled's Toolkit toasts, such as when End Run can't be used or a reward kicks in at the start of a run. Those toasts also go to the Notifications history.
- Exiled's Toolkit 0.11.0 or newer is now required.
- Removed the `UiScale` setting under Interface, since the messages now use the Toolkit's UI size.
- Made for Survival Log 1.1.19611.

## 0.10.0

- New: `UiScale` under Interface lets you set the size of New Loop Plus's short messages on screen, from 75% to 200%, separately from Exiled's Toolkit's UI size. At 0, the default, they match the Toolkit's size. Needs Exiled's Toolkit 0.11.0 or newer.
- Made for Survival Log 1.1.19611.

## 0.9.2

- Opening game screens is a little lighter. End Run now checks the pause menu only when the pause menu opens, instead of every time any game screen loads.
- Made for Survival Log 1.1.19611.

## 0.9.1

- Fixed: a drone back from a very short trip (with Drone Pilot or Fast Rotors) stayed invisible on its hub and showed no flights after that. It now shows when it lands. A drone that is invisible now shows again after its next trip, or when you load the save.

## 0.9.0

- Eleven new loop rewards in the talents file, all switched off. Switch them on in the Talents tab or with `"enabled": true` in the file.
- Long-Range Scavenging and Trade Routes: the drone can scavenge or trade up to five more times a day. Five levels each.
- Good Neighbor: each basket sent to the neighbor or your companion gives up to 25 more affinity. Five levels.
- Packed Fresh, Quick Hands, Solar Tuning and Generator Tuning: backpack food keeps up to twice as long, crafting takes up to 50% less time, and solar panels and generators make up to 50% more power. Ten levels each.
- Fast Rotors: every drone trip takes up to 75% less time. Five levels.
- Seasoned Explorer: up to 500 more Max Exposure while exploring. Ten levels.
- Dealer Discount: vehicles cost up to 50% less. Ten levels.
- Shortcuts: travel before the disaster takes up to 50% less time, with or without a vehicle. Ten levels.
- Resourceful Management past level 3: the phone's three bigger loans now go up with your level, up to 3800 / 4600 / 5500 at level 8. Before, they stopped at 1800.
- These new rewards stack with survival plans and other rewards that do the same thing.
- The Talents tab's NEW REWARD can use these effects too.
- Made for Survival Log 1.1.19611.

## 0.8.0

- Five more levels for seventeen loop rewards in the talents file, all switched off. Switch them on in the Talents tab or with `"enabled": true` in the file.
- Early Riser, Savings Account, Encumbrance, Clearance, Bulk Bargains, Hoarding Habit, Quick Fortification and Gratitude go from five levels to ten.
- Resourceful Management, Interior Decorator, Energy Saver, Bargaining, Deep Freeze, Long Harvest and Cold-Resistant Constitution go from three levels to eight.
- Mental Toughness goes to ten levels. Its new levels give 80 to 100 Morale and can be used two to four times.
- Mold Master goes to eight levels, from 15% to 100%. The game's level 3 already reaches 100%, so levels 2 and 3 are weaker than before.
- A loop reward can now have up to ten levels, in the talents file and the Talents tab.
- New setting `EndlessRewardsEverywhere` under Loop, off by default: offers the endless mode loop rewards in every mode, and makes them work there as they do in endless. The camp rewards and Cartographer stay endless only. Applies at the next game start.
- Made for Survival Log 1.1.19611.

## 0.7.0

- Five new loop rewards in the talents file, all switched off. Switch them on in the Talents tab or with `"enabled": true` in the file. Each has five levels.
- Tinkerer: crafting at a workbench has a 5% to 30% chance to give one of the materials back.
- Family Recipe: fresh ingredients and exact recipes add up to 15 more cooking quality. From level 3, multi-pot cooking unlocks at Cooking Level 1 instead of 3.
- Brewmaster: brewing takes up to 50% less time. From level 3, each bottle needs less Satiety, so a brew gives more bottles.
- Drone Pilot: trade drone trips take as little as 30 minutes instead of 60. Level 3 gives one more trade a day, level 5 two more.
- Hardened Defenses: zombies do up to 50% less bite damage to doors, windows and defenses.
- Brewmaster, Drone Pilot and Hardened Defenses stack with the game's Cellar Craft, Not a Drop Wasted, Endurance Drone and Iron Defense survival plans.
- The Talents tab's NEW REWARD can use these effects too.
- Made for Survival Log 1.1.19611.

## 0.6.3

- The short messages New Loop Plus shows on screen can be drawn bigger or smaller with the UI size setting of Exiled's Toolkit 0.10.0 or newer. A change shows at once.
- The Talents tab takes the size of the Mod Manager window it sits in (Mod Manager 0.8.3 or newer). End Run and its dialog keep the game's size, like the rest of the pause menu.
- Made for Survival Log 1.1.19611.

## 0.6.2

- Less stutter. The talent and reward tables are only rewritten when the game reloads them, and the background checks now take turns instead of all running in the same frame.

## 0.6.1

- End Run shows the moment the Esc menu opens, instead of popping in a moment later.

## 0.6.0

- Eighteen new loop rewards in the talents file, all switched off. Switch them on in the Talents tab or with `"enabled": true` in the file.
- Ten use effects the game already has: Prepper (more time before the disaster, more shopping weight), Insulated Pack (backpack items keep longer), Quick Rest (faster stamina from resting), Every Crumb Counts (the Ration Press keeps more nutrition), Field Kit (start with random materials, seeds and medicine), Solar Engineer (more solar power), Trapper (traps catch more often), Quick Learner (faster Production skill), Old Friend (start with an HK-1 sorting robot and its blueprints) and Light Footed (exposure builds slower).
- Eight have effects made by New Loop Plus: Interest (Planning Points on what you kept from the last loop), Safety Net (a run that pays too few Planning Points is topped up), Extra Pick (more rewards to choose from at the end of each day), Crisis Veteran (more Planning Points from crises and events), Second Wind (survive running out of Life once or twice per run), Lucky Finds (a chance to find one more of an item when searching a container), Muscle Memory (keep part of the skill levels the last run gained) and Scout's Notes (start with drone trading posts already found).
- Muscle Memory keeps the last run's skill levels in `BepInEx\config\NewLoopPlus.MuscleMemory.txt`. Delete it to start over.
- The Talents tab's NEW REWARD can use all of these effects, plus robots at the start of a run.
- The icon picker in the Talents tab offers every talent and item image in the game, grouped by kind.

## 0.5.0

- A Talents tab on New Loop Plus's page in the Mod Manager (0.7.0 or newer). It lists every loop reward, and you can change what each one costs, how many levels it has, its numbers, its text, and switch the file's rewards on or off. NEW REWARD makes a reward of your own from the effects the game's rewards use, with an icon, a name, a column and text that writes itself from the numbers. SAVE writes the talents file, and changes apply at the next game start.
- A talent in the talents file can now have `gives`, a list of the game effects each level gives. The Talents tab writes these for you.
- Saving from the tab drops the comments in the talents file. The file as it was before is kept next to it as `NewLoopPlus.Talents.json.bak`.
- After a game update, Mod Manager can tell you if this mod may need an update.

## 0.4.0

- A talents file, `BepInEx\config\NewLoopPlus.Talents.json`, for changing loop rewards by hand: costs, buffs, text, extra levels and new talents. Read once at game start.
- Ten talents the game never offers are in the file, all switched off: Driver, No-Till Soil, Trailblazer, Liaison and Radio Station as the game left them, and Well-Connected, Last-Minute Preparation, Resourceful, Yoga Master and Shut-In with new effects in place of the unfinished ones.
- Exiled's Toolkit 0.4.0 or newer is optional. With it, the points multipliers and the starting bonus you change on the Mods screen take effect right away. Without it, they take effect the next time you start the game.
- Mod Manager's Mods screen links to this changelog.

## 0.3.0

- A starting bonus for each new loop: extra Planning Points paid as the loop reward screen opens after a run, so you can spend them there.
- A multiplier for the Planning Points a new endless game starts with.
- The Planning Points multipliers and the starting bonus can be changed on the Mod Manager's Mods screen without restarting the game. Cost settings still apply at the next game start.
- Mod Manager's Mods screen shows the mod's name, description, category and links.
- Needs Exiled's Toolkit 0.4.0 or newer.

## 0.2.0

- Planning Points multipliers: one overall, plus one each for survival points, crises and events, and days survived.
- A cost multiplier for loop reward upgrades, with your own multiplier for single talents by ID.
- Resetting the upgrade screen refunds what you paid.

## 0.1.0

- First release.
- An End Run button in the pause menu ends the run as a death after you confirm.
- The confirm dialog shows the Planning Points the death screen will pay.
