# Fantasy VR RPG architecture

## Runtime and boundaries

Target a standalone Quest 3 build on Unity 6 LTS with URP, OpenXR, the Input System, and XR Interaction Toolkit. Use a small desktop/test input adapter for repeatable development checks. Pin the editor and package versions once a clean project imports and the Quest build deploys. The on-device build uses Android and ARM64. Confirm OpenXR and controller profiles against the selected package version using Unity’s Project Validation.

| Area | Owns | Main outputs |
|---|---|---|
| Game rules | Inventory, recipes, commissions, shop investment, tool and equipment effects | Validated commands and state changes |
| World generation | Seed, axial coordinates, terrain and route descriptors, spawn definitions | Deterministic region and chunk descriptions |
| World streaming | Load priority, mesh and prefab activation, pooling, chunk lifetime | A bounded, traversable neighborhood |
| XR gameplay | Locomotion, grab and tool pose, swing validation, physical forge interaction | The same gameplay commands used by the desktop adapter |
| Presentation | Readable map, prompts, audio, haptics, material and upgrade feedback | Player feedback derived from game state |
| Persistence | Save version, generator version, world seed, inventory and world deltas | Complete snapshots for restart and recovery |

Keep the world descriptors and economy commands independent of scene objects. Scene components register stable entity IDs when they activate. Authored content can use ScriptableObjects for definitions, with save records storing stable content IDs and quantities. A local bootstrap scene owns the player rig and services. One playable scene connects the systems.

## World generation

Use pointy-top hexes in axial coordinates `(q, r)`. Each cell has six neighbors, a biome, six edge descriptors, and up to a bounded number of spawn markers. Start with a finite region of about three rings around town and tune tile size against travel time. A starting radius of 12–16 meters per hex gives a useful scale for greyboxing. Use a larger region only when the tested loop benefits from it.

1. **Lay out the region.** Put the starting town at the origin. Reserve reachable forest, cave, and lake cells and a walkable trail network to them. Guarantee one valid route from town to each required resource, using authored biome variants with explicit entrances. Secondary towns can later use the same settlement descriptor and connected routes.
2. **Assign biomes and trails.** Use seeded noise or clustered biome selection across the remaining cells. Resolve an edge once using a canonical coordinate pair so its two neighboring cells agree on traversal, trail placement, and height. Start with matched, level edges and put elevation inside the tile where it can be authored safely.
3. **Place and validate content.** Use separate deterministic streams derived from seed, coordinate, and content slot for props, resource nodes, and encounters. Leave paths and entrances clear. A cave is an authored interior kit with a walkable entrance and ore slots. A lake has dry access to a harvestable shoreline node. Validate required material yields and reachability before committing the region. Use a known-good layout as a fallback after a bounded number of attempts.
4. **Publish descriptors.** Generation produces plain data before renderer or prefab activation. Use stable IDs such as region ID plus coordinate, resource type, and authored slot. Keep the generator version fixed for a saved world, or explicitly migrate IDs and deltas before changing its layout rules.

Travel should look continuous. The region map may show hexes and discovered sites. From eye level, shared edge geometry, landmarks, paths, and vegetation should carry navigation. Give first-time players directions from the board and route markers in the world.

### Chunk streaming

Group approximately 3×3 axial cells per chunk initially. Derive chunk coordinates with mathematical floor division, including negative axes. Load the player’s chunk and a configurable neighbor buffer. Prioritize the direction of travel, keep a buffer beyond the playable boundary, and use a short unload delay to prevent thrashing when players cross back and forth. Spawn the player only when the starting ground, collision, and critical interactables are ready.

Build visual terrain and static scenery from chunk-local meshes. Use simplified physics meshes or primitive colliders, and pool nodes and enemies with explicit reset and restore rules. Build or activate a bounded amount of work per frame. Generation math can move off the main thread later if it shows up in a profile. Unity scene objects and physics registration belong in the main-thread activation step. Cancel stale requests when the player changes course and keep old ground active until replacement collision is ready. Remove unloaded objects from interaction queries and AI updates before returning them to a pool.

Start with baked or unlit lighting for mobile, a small shared material set, low-poly forest variants, texture atlases, and opaque or tightly bounded lake surfaces. Instance repeated props or merge them into chunk scenery as profiling warrants. Keep caves and dense stands useful as visibility breaks. Avoid per-cell update loops and leave distant creatures dormant. Configure headset stereo rendering using the validated Unity/OpenXR project settings.

## Interaction and feedback

| Activity | First implementation | State boundary |
|---|---|---|
| Walk and turn | Thumbstick movement, snap turning, comfort vignette option, and a controlled initial spawn. Desktop input provides an equivalent traversal check. | Locomotion queries ready walkable space. Tracking and turning never count as tool motion. |
| Chop and mine | Grab or equip the tool. Use its swept head or blade to strike a valid part of the resource. Give a clear visual mark, audio and haptic pulse. | A confirmed strike reduces work remaining on that node. Final harvest claims its yield once. |
| Fight | One mossling with approach, tell, attack, and recovery. A sword hit uses swept contact and a simple minimum swing quality rule. | One valid damage event per target per swing. One loot claim per defeated spawn cycle. |
| Forge | Select the recipe, seat a blank on the anvil, and complete a few deliberate hammer strikes. Give each strike visible progress. | A work order reserves inputs. Completion commits a single output and consumes the reservation. Cancellation returns reserved inputs. |
| Deliver and invest | Interact at the notice board or shop counter with an explicit confirmation and cost/reward display. | Validate quest state, item, and funds before applying the change and saving it. |

Normalize tool velocity and swing direction in tracking space so snap turning and artificial locomotion cannot create free hits. Ignore samples after a tracking loss or reset, sweep between reliable samples, and use a brief reset window to distinguish separate swings. Keep per-swing thresholds tunable. The first slice only needs reliable strokes. Later sword forms can score direction, trajectory, speed, orientation, and accuracy and feed both player practice and character progression.

## Game rules and persistence

Use inventory item IDs with integer quantities. A commission has explicit offered, accepted, crafted, and delivered states. Register board and shop IDs on the settlement. Model an investment as a persistent level or upgrade on that shop, with its benefit exposed through the relevant crafting or service rule. Model equipment by item instance or definition with modifiers read by the tool and combat rules. The single-town slice can use one global inventory and gold balance.

A state change should validate all preconditions before mutation. For example, delivery removes the completed item, transitions the commission, and grants gold together. A repeated delivery, harvest, forge completion, or investment input cannot duplicate the reward or charge. Stage in-progress forging as a serializable reservation or explicitly roll it back on interruption. Keep saves on the device, use a schema version, and store the seed, generator version, inventory, quest and shop state, and deltas for depleted nodes, encounters, and discovered landmarks. Write recoverable snapshots using a temporary file and a platform-tested replacement strategy.

For the first slice, a site stays depleted during its outing and can replenish after a town return. Use an eligibility rule that permits recovery if the player harvested before taking the contract or spent the needed resources on equipment. Reset per-outing deltas at an explicit transition and repopulate live sites as well as sites that later stream in. On defeat, return the player to town with the inventory intact. On restart, town spawn is sufficient if the save correctly restores collected resources, progression and the state of any forge reservation.

## Quest performance target

Use 72 Hz as the initial headset acceptance target, about 13.9 ms per frame. Measure CPU and GPU time independently. Record a representative warm-device route through town, forest combat, cave mining, the lake, a chunk boundary, and the return trip. Collect frame timings, stale frames, peak active chunks, active AI, and memory as aids to diagnosis. Check that repeated crossing and suspend/resume keep the game consistent. The project can adopt higher refresh targets after the 72 Hz baseline is clean.

References: [Unity’s Meta Quest development workflow](https://docs.unity3d.com/6000.0/Documentation/Manual/xr-meta-quest-develop.html) · [Unity OpenXR input setup](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.16/manual/input.html) · [Meta OVR Metrics Tool](https://developers.meta.com/horizon/documentation/native/android/ts-ovrmetricstool/)
