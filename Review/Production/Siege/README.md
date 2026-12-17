# Crown Siege

The [approved reference](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Siege.png) puts the Catapult in row 1 and the Trebuchet in row 2. These Unity captures follow the same left-to-right progression.

![Four Catapults](Catapult.png)
![Four Trebuchets](Trebuchet.png)

The Catapult carries a bowl, torsion windlass, low chassis and four moving spoked wheels. The Trebuchet stays planted on twin sills, with a separate sling and suspended counterweight. Iron mounts, gold inlays, blue lion shields and cast finials distinguish the stages. Check I against II at small scale since both use predominantly timber.

Run Blender with `Tools/ArtProduction/wheelwright.py -- Catapult Trebuchet review` from the project root. [The engine profiles](../../../Tools/ArtProduction/engines.py) share a material with the wagon. Each of the eight models has three LODs. All six joints have independent local transforms. Exercise **Run** in Unit Showcase for a loaded motion study. Movement is for display. The demonstration cannot inflict damage, earn a deed or fire a projectile.

[12,600 sampled poses](Poses.csv) cover 108 variations in this snapshot of the gallery. For people, the last two columns give vertical root and foot travel in normalized height units. For machines, the same columns report angular travel of the main arm and winch in degrees.
