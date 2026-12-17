# B01 Settlement Wagon to B02 Encampment

Launch the development player with `-wagon`, or enable **Start With Wagon** on LivingSettlement in a local Editor session. Select **Found campsite** in the lower right. After 24 simulation ticks, choose the five roles as usual. The scenario uses **Crownmere-Wagon.json**. The normal launch still starts at B02 with five people, no Scout and its existing **Crownmere-M1B.json** save.

| Stage | Evidence |
| --- | --- |
| Crown B01 | [Blender study](Crown-B01-bench.png) · [Game view](01-Arrival.png) · [Wagon](02-Wagon.png) |
| Deployment | [Packing down the cover](03-Unpacking.png) · [Crown B02](04-Encampment.png) |
| Worker shadows and B06 | [Harvesting](03-Felling.png) · [Work in progress](07-Frame-4.png) · [Lumber Shed](08-Shed.png) |

![Wagon in Crownmere](02-Wagon.png)

B01 arrives at the designated clearing. Deployment moves the axles, lantern and canvas within the founding area. The preselected plot keeps both mirrored starts valid. Free travel, the Grove Wandering Seed and the Keep upgrade remain future work. The 2.4-second deployment is a prototype presentation interval in the optional scenario. Default starting stock, skill progression and construction costs are unchanged.

[Eleven Play mode checks](Results.txt) covered the button, repeated input, saving during deployment, returning to the same tick, the single camp and workforce, real delivery and reset. The full [founding regression](../../../Assets/LivingSettlement/Editor/QAFounding.cs) also checks both banks, inventory, identical revealed tiles, the existing south door, a save without optional wagon fields and invalid timers. The first validator incorrectly rejected resource tickets visible to waiting founders. Unclaimed trees and berries now survive reload. A job reservation or a shed in a packed snapshot is still rejected.

Run the Blender entry point `Tools/ArtProduction/wheelwright.py -- B01 bake review` with the project root as the working directory. The wagon has 11,686, 4,782 and 2,882 triangles across the three LODs. Wood, end grain, paint, canvas and metal share the workshop material. The field uses the lowest-detail worker rigs and a stencil pass on terrain heights for silhouettes. Contact shading remains active in the gallery. No changes to M1A are needed.
