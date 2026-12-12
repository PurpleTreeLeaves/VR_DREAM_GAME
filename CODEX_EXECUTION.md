# Codex execution guide

Use this handoff to implement the first playable version of the fantasy VR RPG described in [README.md](README.md) and [ARCHITECTURE.md](ARCHITECTURE.md). Begin implementation only when the user asks for it. The first end-to-end goal is to take a town contract, gather the ingredients outside town, forge and deliver the item, spend gold on the smithy, and make equipment from surplus materials.

## Project setup

Use a standalone Unity 6 LTS project for Quest 3. Inspect the selected workspace and any existing repository before writing files. Use the designated RPG project if one exists. In a new project, pin the editor and package versions, include the Unity project settings and package lock, and keep generated Unity caches out of version control.

Set up one project entry scene and log an explicit startup error for incompatible packages or missing required content. Keep controller actions in a named Input Actions asset. Open the main scene from the editor and document the exact desktop controls. Record the exact Quest build steps, including Android modules, OpenXR feature group, controller interaction profile, build target, and how to install locally. Check Unity’s Project Validation after choosing the package versions.

## Implementation sequence

| Milestone | Work | Exit check |
|---|---|---|
| **1. Quest scaffold** | Set up URP and OpenXR, the XR rig, grab or equip, interaction actions, locomotion, snap turning, and a greybox station. Add a desktop or simulated input path that calls the same gameplay rules. | The headset build launches into the scene. Head and both controllers track, locomotion and snap turn work, and a controller can interact with the test station. Record the first CPU/GPU timing sample. |
| **2. Seeded world and streaming** | Add the axial grid, deterministic region description, authored biome kits, guaranteed starting routes, chunk activation, collision and unload. Show the destination and route from town. | Town, forest, cave and lake connect on repeatable seeds. Walking the starter path in both directions produces no terrain holes, invisible walls, lost spawns, or accumulating active chunks. |
| **3. Field interactions** | Add a timber node, iron vein, shoreline crystal, mossling encounter, combat loot, basic inventory display and defeat recovery. | Correct actions award the expected materials. Wrong tools and duplicate inputs produce no reward. Fully and partially depleted sites behave consistently across the chosen unload policy. |
| **4. Forge, commissions, and shop** | Implement the starter recipe and hammer interaction, delivery, gold, smithy investment, and one equipment recipe. Add versioned saves and station feedback. | The whole expedition loop works from a fresh save. Gold and forge inputs are each applied once, and the upgrade visibly affects subsequent play. Relaunch restores the resulting state. |
| **5. Headset playtest and handoff** | Profile a complete route. Tune interaction tolerance, visual legibility, comfort, and streaming spikes. Produce a local Quest development build when the build environment supports it. | Complete the acceptance checks below and report headset measurements, build location, and any specific unverified checks. |

If tooling or hardware blocks an exit check, capture the exact check and blocker. Continue with independent rules, deterministic world checks, and editor work where available. Label each result by where it ran.

## Starter content and balance

Create one town with a notice board, forge, and smithy counter. Put one forest, one accessible cave, and one magical lake on the starting trail network. Add a basic axe, pick, and sword to the starting kit. Place enough guaranteed timber and iron for a minimum route and a surplus route. Ensure the crystal is reachable without swimming or requiring a creature kill.

| Item or action | Proposed first-pass rule |
|---|---|
| Timber node | Yields 2 timber per completed chop. At least two nodes are reachable in the starter region. |
| Iron vein | Yields 2 iron per completed mining interaction. At least two veins are reachable in the starter region. |
| Lake crystal | Yields 1 crystal from a shoreline deposit. |
| Mossling | Drops 1 fang. Visible attack tell and recovery allow the player to disengage with the basic sword. |
| Lake Lantern | Costs 2 timber, 2 iron, and 1 crystal at the forge. Delivery pays 35 gold. |
| Smithy investment | Costs 25 gold. Unlocks a tool tune-up that visibly reduces the work to harvest a node. Keep any fee within the remaining first-contract payout or include the first tune-up in the investment. |
| Fangsteel Sword | Costs 1 timber, 1 iron, and 1 fang. Give it an observable advantage over the basic sword, such as one fewer successful hit against the first mossling. |

Use the numbers to make the loop testable and expose them in content data for tuning. Keep the commission craft and personal equipment craft as explicit recipe selections so surplus cannot be consumed accidentally by station context alone.

## Acceptance checks

- **Full outing** — Accept the lantern commission. Harvest wood, ore, and crystal, kill the mossling on the optional route, craft and deliver the lantern, invest at the smithy, and make the sword. Confirm the remaining inventory and gold match the recipes and rewards. Compare the same enemy encounter with both swords and the same node type before and after the tool upgrade.
- **Minimum outing** — Complete the contract without fighting or gathering surplus. Return after spending required ingredients elsewhere and verify replacement materials remain obtainable.
- **Generation** — Use a fixed seed for the reference playtest and exercise at least 100 seeds in lightweight generation checks. Assert starter resource reachability, minimum yields, matching shared edges, valid interiors, stable spawn IDs, and repeatable descriptors. Cover negative axial coordinates and crossing a chunk edge in either direction.
- **Interactions** — Hold contact across multiple frames, rapid-fire inputs, release and regrab, snap-turn during a swing, and lose/recover tracking. Verify the relevant actions occur once and invalid strokes produce clear feedback. Switch chunks with a depleted node and verify its state persists until replenishment.
- **Economy and saves** — Attempt insufficient-funds investments, repeat a delivery action, cancel a forge reservation, close and restart during an order, and reload after delivery and investment. Ensure no duplicate loot, gold, output, or upgrade charge. Preserve an older valid snapshot if a write is interrupted. Confirm defeat preserves the pack and returns the player to a safe spot.
- **Headset route** — Play on a Quest 3 through town, wilderness, combat, the forge, and the return trip. Run a warm-device pass with Meta’s metrics HUD. Use the 72 Hz target in the architecture and report observed frame rate, CPU and GPU frame times, sustained misses at chunk boundaries, and memory or active-object growth across repeat crossings. Confirm suspend/resume restores input and the world state.
- **Handoff** — Record Unity and package versions, scene entry point, desktop and Quest controls, starter seed, build steps, test results and any unverified device behavior. Give the build artifact location if a build was produced.

## Stop point for the first delivery

Deliver the bounded single-player expedition. Keep data boundaries open for more settlements, sword forms, material properties, and a more responsive economy. Add those features in later implementation requests once the first expedition has been played on a headset.
