# Design notes from this conversation

These notes supplement `design-source.md`; they do not silently finalize its open systems.

## User directions

- A shared threat is the current campaign motivation. Details remain open.
- Death should be a setback with some inherited progress. Players should generally want to survive.
- Passing time and new leaders can explain different kingdom bosses across generations.
- Mutation may combine randomness with limited choice. Exact rules remain open.
- Town interactions may combine direct exploration and menus. Exact presentation remains open.
- Explore the character creator first, then combat, recruiting/travel and succession.
- Initial creation uses broad biological feature mixtures shaping the whole creature. Hexagonal pickers supersede the earlier animal-family slider approach for the opening screen. Pure random generation is an option.
- The protagonist is a mutant. Animal ancestry should not hard-lock their physical adaptations.
- A founder can already be hybrid. Starting values and power limits need experimentation.
- Characters need to manipulate weapons. For avian anatomy, use wing-arms with gripping functionality, inspired by the functional idea of the Rito without copying their designs. Separate back-mounted wings were rejected as the default direction.
- Feathered, membrane and mixed wings are possible exploration directions. Progressive development from partial wings to flight is acceptable; there is no universal rule that every character starts without flight.
- Heirs allow limited customization affecting both appearance and mechanical traits.
- Some learned skills/abilities carry to children at reduced proficiency. Balance remains open. A training mechanic was not established.
- Recruitable companions are generated. Combat abilities may be visible at recruitment while motives, honesty and loyalty emerge through experience.
- A rescue opportunity for fallen companions and the protagonist is acceptable. Keep detailed rescue rules open. Actual protagonist death leads to succession.
- Combat can mix careful decisions, quicker fights and powerful abilities. Pacing needs testing.
- A downloadable game is the expected direction. Godot with C# was recommended and is used for this initial experiment.

## Prototype assumptions, not game decisions

- The older development lab uses independent 0–100 ancestry and feature values. The opening creator instead uses normalized biological mixtures per category.
- The preview offers three child candidates and allows repeated previews.
- Child biological variation is currently ±14 points; heir customization is ±8 points around the generated baseline.
- Learned proficiency retention is currently 45–70% of the parent's value.
- Heir colour adjustment is ±0.08 hue. Marking and wing construction variation is fixed after generating the heir.
- Physical descriptors use provisional thresholds. Capabilities have no implemented tactical effect yet.
- The older lab derives wing construction from an appearance seed. The new creator uses forelimb anatomy and covering mixtures; its precise placement and silhouette rules remain provisional.
- The current succession flow is a development lab, not the campaign's death or reproduction interface.
- This prototype previews solo continuation. Partner inheritance, partner benefits and the no-heir fallback have not been implemented.
- The latest comment ties the roguelite structure to passing characteristics to children; it does not settle all NPC evolution capabilities.

## Next implementation work

Review whether broad controls produce coherent, distinct mutant concepts. Then use a small hex combat scene to test whether their adaptations create useful differences. Keep art replaceable and avoid settling all balancing formulas before there is playable feedback.

## Creator correction and current prototype

The user requested hexagonal feature controls across the concepts that make up an animal. Covering is the example: fur, feathers and scales combine into a biological mix; animal identity should emerge from features rather than a direct avian/ursine percentage control. Broad anatomy rules place those features on arms, feet and other regions, without an individual-part editor in initial creation.

The opening scene now creates a single founder and confirms it into a saved snapshot. Inheritance experiments remain in a separate development launch profile. The nine categories, six anchors per hex, regional rendering rules and constrained mixture space are prototype choices to evaluate. The procedural preview remains concept art; the user has explicitly called for better art. No final production style, tactical effect, starting budget or new reproduction rule is established by this change.
