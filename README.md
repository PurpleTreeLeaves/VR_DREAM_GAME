# Fantasy VR RPG

A standalone, exploration-and-crafting RPG for Meta Quest 3, planned in Unity. You are an adventurer who makes a living at the forge. A town commission gives you a reason to venture out, and what you choose to bring home changes both your equipment and the town's workshop.

## The game loop

1. Take a commission from a town notice board. See the required materials, gold reward, and where locals have found those materials.
2. Walk into the frontier. Chop timber in the forest, mine ore in a cave, and find gems around magical lakes. Fight monsters for materials with their own uses.
3. Return to the forge. Work the raw materials into the requested item and deliver it to earn gold.
4. Choose how to use what you brought home. Invest gold in a shop to improve its capabilities, and turn surplus materials into equipment for the next trip.
5. Take a harder or different commission. New equipment, recipes, and routes give the next expedition a purpose.

### What should feel different in VR

Mining, woodcutting, forging, and combat each give the hands a different job. Mining has a target on the vein. Chopping rewards a clear swing through the cut. Forging involves placing a blank and striking it at the anvil. Combat asks players to choose when to swing and when to back away. The slice uses forgiving contact and readable feedback. The longer-term design adds sword forms, material properties, and gear whose reach and handling reflect how it was made.

The hex grid organizes the world behind the scenes and can appear on the map. In first person, the player walks a continuous trail between town and wilderness. Towns serve as familiar workshop hubs. Forests supply timber and creature encounters, caves supply ore in sheltered routes, and magical lakes supply rare ingredients and visible landmarks.

### First playable expedition

| Step | Working example |
|---|---|
| Start in a town | Take the **Lake Lantern** commission from the notice board. Find a forge and a smithy counter nearby. Start with a basic axe, pick, and sword. |
| Follow leads | Find timber in a forest, iron in a cave, and a crystal at a magical lake. A mossling in the forest offers an optional fight and drops a fang. |
| Make the delivery | Forge and deliver the lantern using 2 timber, 2 iron, and 1 crystal. Earn 35 gold. |
| Fund an improvement | Invest 25 gold in the town smithy to unlock a workbench upgrade that makes gathering tools more effective. |
| Make personal equipment | Use 1 extra timber, 1 extra iron, and 1 fang at the forge to craft a Fangsteel Sword. Try it on the next outing. |

The lantern, creature, prices, and recipes are working examples for implementation and tuning. The first outing should offer a short route for players who want to finish the commission and an optional detour for those who want to make their own gear. The shop investment should change what the player can do or make. The sword upgrade should change a result the player can feel on the next encounter.

## Scope and direction

- **First playable** — Single-player, offline, one functioning town, three wilderness biomes, one monster archetype, one repeatable commission, one shop investment, one gear upgrade, and a local save. The architecture supports multiple towns with separate shops as the map expands.
- **After the loop plays well** — More towns and commissions, stronger reasons to choose different materials, sword schools and forms, weapon blanks and geometry, armor and ranged crafting, and local supply and demand. Player-run commerce and multiplayer are longer-term directions from the original design.
- **Separate exploration** — The earlier Arcanum concept used wand-drawn runes and programmable magic. A magical lake can appear in the first slice without defining the spell system.

This project stands on its own, separate from Battle Room and RENZLER. The earlier RPG discussions inform the physical professions, sword forms, and production economy described here.

## Handoff

- [ARCHITECTURE.md](ARCHITECTURE.md) specifies world generation, streaming, interaction, persistence, and Quest performance work.
- [CODEX_EXECUTION.md](CODEX_EXECUTION.md) specifies the first implementation sequence, validation steps, and completion criteria.
