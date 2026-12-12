# Mining lab

Download this branch and copy Assets/Mining into the Assets folder of a fresh Unity 6 LTS 3D project. Unity generates local metadata on import. Choose **Dream → Mining Lab** after compilation. No Play button or XR setup required. The repository is not yet a complete Unity project.

Click the white seam as it moves. Three centered clicks yield two iron, enough for Lake Lantern. The second vein gives surplus. Off-center hits take longer. Return to town to replenish both sites. In Debug and tuning, enable the smithy tune-up and try again. Two centered clicks now yield three iron. Move Perception to compare the blue halo. The numeric roll breakdown is debug-only. State lives in the editor window and can reset on reload.

## Systems under test

The region sets host quality, the site sets seam quality and purity, and the outing sets the roll. Each normalized property uses the quantity-weighted mean less 0.1 population SD scaled by remaining inexperience. Add tool, perception and execution bonuses plus Gaussian variation whose SD falls from 8 to 1 with proficiency. Clamp to 0–100. These are trial values. Keep one vein instance per site across chunk changes. Pass the current outing and a distinct increasing ID per swing. Repeated contacts must use the same ID.

Mining XP arrives on extraction. Every two Mining levels currently grant one Gathering level and one global SP. Capacity stops leveling, while harvesting remains possible. A precise extraction is required to pass level 24. High perception and advanced Mining grant bonus XP. All thresholds are placeholders. Shared progression across professions, spending SP, save files, shop purchases and commission delivery remain future integrations.

Run **dotnet run --project Checks** with .NET 8 to exercise the shared rules. The editor UI uses a simulated halo and one-dimensional contact. Next compare target readability and effort with real tracked contact, a material emission shader and Quest timing measurements.
