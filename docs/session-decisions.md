# Design notes from this conversation

These notes supplement `design-source.md`; they do not silently finalize its open systems.

## User directions

- A shared threat is the current campaign motivation. Details remain open.
- Death should be a setback with some inherited progress. Players should generally want to survive.
- Passing time and new leaders can explain different kingdom bosses across generations.
- Mutation may combine randomness with limited choice. Exact rules remain open.
- Town interactions may combine direct exploration and menus. Exact presentation remains open.
- Explore the character creator first, then combat, recruiting/travel and succession.
- Initial creation uses broad ancestry and physical controls, shaping the whole creature. Explore sliders and a two-dimensional picker. Pure random generation is an option.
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

- All influences and features currently use a 0–100 scale.
- The preview offers three child candidates and allows repeated previews.
- Child biological variation is currently ±14 points; heir customization is ±8 points around the generated baseline.
- Learned proficiency retention is currently 45–70% of the parent's value.
- Heir colour adjustment is ±0.08 hue. Marking and wing construction variation is fixed after generating the heir.
- Physical descriptors use provisional thresholds. Capabilities have no implemented tactical effect yet.
- Wing construction currently comes from an appearance seed, while broad ancestry and physical traits affect the silhouette. A more sophisticated morphological model remains future work.
- The current succession flow is a development lab, not the campaign's death or reproduction interface.
- This prototype previews solo continuation. Partner inheritance, partner benefits and the no-heir fallback have not been implemented.
- The latest comment ties the roguelite structure to passing characteristics to children; it does not settle all NPC evolution capabilities.

## Next implementation work

Review whether broad controls produce coherent, distinct mutant concepts. Then use a small hex combat scene to test whether their adaptations create useful differences. Keep art replaceable and avoid settling all balancing formulas before there is playable feedback.
