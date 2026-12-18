# Anthropomorphic RPG — Living Game Design Document

**Working title:** TBD\
**Last updated:** 2026-12-17\
**Version:** 0.14 — progression, heirlooms and flexible art direction\
**Status:** Living design document; not a finalized specification.

## 1. Vision

Develop an original, likely 2D RPG set in a fantasy world populated by anthropomorphic animal peoples. Players develop their own evolving mutant lineage across generations in an anthropomorphic world, traveling between settlements and leading a recruited party in tactical roguelite combat.

Use familiar RPG concepts where helpful, but explore distinctive character creation, ancestry, party composition, and interactions. Originality does not require reinventing every class archetype.

## 2. Design decisions and status

| Topic | Current direction | Status |
| --- | --- | --- |
| Presentation | Likely 2D | Preferred |
| Setting | Anthropomorphic animal world | Established |
| Nations | Nine broad animal-based cultural groupings | Working roster |
| Character creation | Players choose and customize characters | Established |
| Ancestry | Mixed, evolving animal ancestry; characters may lean toward one or several animal families, with racial abilities and stat modifiers | Mixed ancestry direction established; representation/rules open |
| Classes | Classes provide their own abilities and stat effects | Established |
| Subclasses | Broad class families with specializations; cross-class combinations possible | Exploratory |
| Gameplay | 2D roguelite RPG with party-based tactical combat | Established; exact tactical rules open |
| Starting party | Begin with one player-created protagonist and recruit companions during the journey | Established |
| World travel | Each run starts at stage one, at a location appropriate to the current protagonist’s ancestry; later routing may combine progression with choices and variation | Ancestry-dependent starting location established; exact selection and later routes open |
| Campaign objective | Defeat a boss in each of approximately seven to nine kingdoms, then defeat a final boss; kingdoms can have alternative boss/ruler candidates | Established structure; boss rotation/selection and story details open |
| Key NPCs | Likely fixed, authored characters alongside potentially procedural inhabitants | Preferred, details open |
| Narrative | Maintain a coherent overarching story while allowing procedural journeys and tactical consequences | Established goal; narrative implementation open |
| Character generation | Explore a common range-based model for player and generated NPCs | Exploratory |
| Evolution | Both lifetime evolution and cross-generation inheritance/mutation | Established direction; exact rules open |
| Reproduction | Partner benefits; no direct asexual penalty; survival and ancestry may influence number/variety of potential heirs | Established principles; specific rates and rules open |
| Death | Restart at stage one as an heir, at an ancestry-appropriate starting location; explore asexual continuation if no heir exists; no consequence-free voluntary retirement | Run reset and ancestry-based start established; death-only advancement preferred, fallback/transition details open |
| Ageing | Time may pass between generations; companions can age and potentially die naturally over multiple runs | Preferred concept; timescales/lifespans open |
| Inherited reputation | Ancestors’ reputation can matter, but descendants do not simply inherit full reputation | Established direction; effects and other inheritance rules open |
| Travel resources | Manage travelling party supplies, condition, wealth and morale/relationships | Broadly supported; specific resources/economy open |
| Party loyalty | Companions may die or depart, including due to low loyalty; some may stay with the lineage | Established consequences; specific rules open |
| Party capacity | Travelling party has upgradeable capacity; select a smaller combat party of roughly four | Separation and expandable travel capacity established; combat cap provisional |
| Combat initiative | Individual initiative, potentially derived from speed and modifiers | Preferred timing direction; formula/actions open |
| Battlefield | Hexagonal tactical grid; meaningful terrain and ancestry interactions | Hex grid established; terrain rules open |
| Actions | Likely move plus one action; exact action economy undecided | Prototype suggestion |
| Player-facing relationships | Qualitative labels (e.g., low/high loyalty) rather than exact numbers by default | Preferred; underlying values likely numeric |
| Travelling party roles | Player-assigned, one occupant per role and at most one role per companion; unassigned companions allowed | Assignment limits established; role effects open |
| Contextual resolution | Activities draw on multiple relevant factors, including skills, ancestry, situational modifiers and relationships | Established design principle; formulas open |
| Culture and personality | Fictional nations may have prejudices, rivalries and distinct attitudes; individuals may vary in morality, honesty and loyalty | Established direction; specific lore/rules open |
| Playability | Not every nation/species needs to be playable | Open |
| Humanoids | Their existence and role are deferred | Open |
| Art style | Pixel art is the provisional first prototype direction; explore alternative styles, concept art, replaceable assets and possible commissioned art | Preferred initial approach; final style open |
| Tone | Mix of humour, adventure and serious themes | Established direction |
| Progression | Prefer development through skills, traits, gear and abilities rather than traditional explicit character levels | Preferred direction; mechanics open |
| Ability resources | Depend on class/ability rather than a single mandatory universal mechanic | Established principle; exact resources TBD |
| Item inheritance | Mark selected items for inheritance; additional inheritance slots unlock through progress | Established direction; slot details/open transfer rules TBD |
| Encounters | Non-boss combat may be avoidable; kingdom bosses must be fought/defeated | Established direction; alternative encounter resolutions open |
| Technology | Godot with C# suggested; Codex-assisted development | Proposed, not selected |

## 3. World and nations

Nations are fictional cultural groupings, not strict biological classifications. Each can contain multiple animal species, variations and individual appearances. The names below are descriptive placeholders rather than final in-world nation names.

| Nation | Example inhabitants |
| --- | --- |
| Avian | Eagles, hawks, falcons, owls, ravens, crows, parrots, pigeons, songbirds, vultures, chickens, ducks, geese, swans, penguins, ostriches, emus |
| Feline | Domestic cats, lions, tigers, leopards, jaguars, cheetahs, cougars, lynxes, bobcats, caracals, servals, ocelots |
| Canine | Domestic dogs (various breeds), wolves, foxes, jackals, coyotes, dingoes, wild dogs, dholes |
| Rodent | Rats, mice, squirrels, chipmunks, beavers, hamsters, rabbits, hares, ferrets, guinea pigs, capybaras, porcupines, chinchillas, marmots |
| Tusker | Pigs, boars, warthogs, elephants, mammoths, rhinoceroses, hippopotamuses, tapirs, peccaries |
| Ursine / Mustelid | Bears, pandas, badgers, wolverines, weasels, martens, skunks |
| Horned | Deer, moose, elk, reindeer, goats, sheep, rams, cattle, bison, buffalo, yaks, antelopes, gazelles |
| Reptilian | Crocodiles, alligators, snakes, lizards, geckos, chameleons, turtles, tortoises |
| Aquatic | Sharks, fish, dolphins, whales, seals, sea lions, walruses, octopuses; exact scope undecided |

### Specific grouping choices

- Rabbits and ferrets belong in the Rodent grouping for this fictional world.
- Bears and mustelid-like animals generally form a single nation; ferrets are an exception.
- Foxes fit within the Canine nation.
- Pigs and elephants can share a nation with other large or tusked animals.
- Reptilian, Aquatic and Horned nations are included in the working world.
- Humanoids are deferred.

### Cultural conflict and individual character

The animal peoples may have prejudices toward other ancestries, nations or mutants, potentially affecting travel, recruitment, social interactions and relationships. Historical rivalry, factional conflict, cultural values and personal experience are possible influences.

Many societies may be prejudiced against outsiders who are not perceived as belonging to their own people. Because the player lineage’s ancestry can shift between generations, the same kingdom may react differently to different descendants. A mixed-ancestry character may resemble or identify with several groups. A protagonist’s current ancestry influences their starting location at the beginning of each run. Potential influences on acceptance include visible phenotype, ancestry affinities, cultural identity, reputation, prior conduct, individual prejudice and faction history; exact recognition and social rules are undecided.

Characters should be able to exhibit different dispositions, morality, occupations and motivations (e.g., kind, cruel, honest, deceitful, opportunistic, thief, criminal, protective, disloyal). These are candidate individual/background attributes, not automatically inherent moral qualities of an entire animal ancestry. The actual political relationships, degrees of prejudice and consequences are undecided.

Mutants may be distrusted or treated in other ways by different societies. Whether different nations view them as threats, outsiders, sacred beings or something else is open. These examples are not finalized lore.

### Unresolved placements

- Hyenas, civets, genets, mongooses, meerkats
- Raccoons, coatis, red pandas
- Otters (Aquatic or Ursine)
- Horses, donkeys, zebras, giraffes, camels, llamas, alpacas
- Frogs, toads, salamanders, axolotls
- Bats, shrews, moles, hedgehogs, pikas
- Marsupials (kangaroos, wallabies, wombats, koalas, possums)
- Armadillos, pangolins, anteaters, aardvarks, sloths
- Primates and humans (deferred)

Do not assume all inhabitants are playable. Potential tiers are starting options, recruitable options, and non-playable populations, but these have not been selected.

## 4. Character model

Keep the character's cultural origin, biological characteristics and profession conceptually separate.

| Component | Purpose |
| --- | --- |
| Nation | Cultural origin, possible affiliations and relationships |
| Ancestry/race | Physical characteristics, racial abilities and innate stat modifiers |
| Class | Learned abilities, class stat effects and advancement |
| Subclass / additional discipline | Potential specialization |
| Appearance | Individual visual customization |
| Background | Life history and experience |
| Personality / values | Individual morality, honesty, prejudices, disposition and motivations |
| Relationships | Loyalty to people, companions, the lineage, a nation or a shared cause |
| Travelling party role | Responsibilities or relationship status outside combat, separate from class |
| Skills / competencies | Individual proficiency in activities such as navigation, speech and negotiation, independently influenced by experience and potentially class or background |

Nation and ancestry need not be identical if mixed ancestry is permitted. A player may create a character with physical characteristics from more than one animal while retaining a distinct cultural affiliation.

The exact rules for nation assignment, relationships, backgrounds, naming, and character generation remain open.

### Core character stats and skills (working set)

The user broadly agreed with the following starting set. Names, scales, formula relationships and balancing remain open.

| Stat | Candidate function |
| --- | --- |
| Strength | Physical damage, carrying capacity |
| Endurance | Health and physical resilience |
| Agility | Movement and evasion |
| Speed | Initiative |
| Intellect | Magic, knowledge and learning |
| Perception | Awareness, accuracy, detection |
| Charisma | Social interactions |
| Willpower | Mental resilience and concentration |

Separate individual skills/competencies (e.g., navigation, negotiation, weapon proficiency, medicine) should be able to develop independently and combine with ancestry, class, background and situational modifiers. This is a working stat model, not a finalized numerical specification.

## 5. Ancestry and biological customization

### Core requirements

- Each race/ancestry has racial abilities and stat buffs or modifiers.
- Animal ancestry influences appearance.
- Consider allowing players to mix and match animal characteristics rather than requiring a single fixed species.
- Explore a two-dimensional or multi-dimensional ancestry customization system, rather than simply choosing a race from a list.
- Environmental adaptation is an area of interest (e.g., aquatic → amphibious → terrestrial, potentially with aerial adaptation).

### Candidate customization model (not finalized)

A visual 2D ancestry/trait map or a small number of sliders might control independent characteristics.

| Candidate dimension | Example spectrum |
| --- | --- |
| Water adaptation | Terrestrial ↔ semi-aquatic/amphibious ↔ aquatic |
| Body build | Lightweight/agile ↔ heavy/robust |
| Flight adaptation | Grounded ↔ gliding ↔ flight-adapted |

These axes are illustrative. The final number of dimensions, meaning of each axis, relationships among them, and effects on gameplay are undecided. Water adaptation and flight adaptation could be separate dimensions rather than mutually exclusive choices.

Potential approaches:
1. Choose a recognizable base animal with adjustable biological characteristics.
2. Blend two animal ancestries, possibly with a slider controlling their relative influence.
3. Choose traits and customize a more freely constructed animal form.
4. Combine an ancestry selection with a 2D trait map or sliders.

Example experimental hybrids: wolf/otter, raven/lynx, rhino/bear, fox/rabbit. These are brainstorming examples, not established lore or required combinations.

#### Ancestry across generations

Characters may lean toward one animal family or have significant affinities with multiple families; ancestry is not necessarily a single fixed race or nation label. For example, a founder may be predominantly feline, a descendant more avian, and another descendant close to multiple families. Each generation can therefore differ in appearance, innate abilities, and social treatment.

One candidate data representation is a set of ancestry affinities or proportions across animal families/species, with meaningful mixed ancestry; whether values are percentages, independent dimensions, ranges or another representation remains open. There is no established 50% threshold or single identity classification rule. A character's nation/culture, ancestry profile and visible characteristics can remain separate concepts.

### Shared character generation and population

Explore using the same underlying character-definition system for player-created characters, NPCs, potential companions and possibly enemies. A character is a collection of continuous characteristics, categorical traits and learned abilities rather than only a fixed species ID.

Candidate continuous characteristics include body mass, height, build, water adaptation, flight adaptation, natural protection and vision. Categorical characteristics may include body covering (fur, feathers, scales or skin) and natural weapons (claws, horns, tusks, teeth or venom).

An ancestry could provide default values and allowable ranges. Individual characters, including automatically generated NPCs, may differ within those ranges. Mixed ancestry could blend or expand those ranges; the rules for combining them remain undecided.

Illustrative ranges on a hypothetical 0–100 scale (not actual game balance):

| Characteristic | Fox | Wolf | Otter |
| --- | --- | --- | --- |
| Body mass | 15–35 | 35–60 | 20–40 |
| Water adaptation | 0–20 | 0–30 | 60–90 |
| Agility | 70–95 | 55–80 | 75–95 |
| Natural protection | 10–30 | 20–40 | 10–30 |

A settlement or nation could supply weighted generation preferences, such as a coastal settlement favoring aquatic adaptation, an Avian capital favoring bird ancestry, or a trading town favoring diverse ancestries.

Open questions:
- Does the player start by selecting an ancestry and customizing within its bounds, or select characteristics first and discover the resulting ancestry?
- Are NPC generation rules identical to player creation, and which differences are allowed?
- Should regional preferences influence ancestry only, individual characteristics, or both?
- Are traits independently sampled, correlated or constrained by compatibility rules?

### Candidate racial traits

| Trait | Example innate ability or effect |
| --- | --- |
| Wings | Gliding or flight |
| Gills | Underwater breathing |
| Claws | Natural attack |
| Horns / tusks | Charging attack |
| Venom | Poison-related attack |
| Echolocation | Detection |
| Thick hide | Natural protection |
| Prehensile tail | Manipulation or utility |
| Night vision | Darkness-related benefits |
| Regeneration | Health recovery |

No specific stat values, racial traits, restrictions, balances, or ability implementations are approved. The earlier slider demonstration used illustrative strength, agility, swimming and aerial mobility modifiers only.

### Open ancestry questions

- Are hybrids actual mixed-ancestry peoples in the world, or is this primarily a flexible character creator?
- Are combinations equally available across nations?
- What limits coexistence of multiple powerful traits?
- How do ancestry features change the character sprite or animations?
- Are traits determined by ancestry, selected independently, or both?
- What distinguishes appearance-only customization from mechanical changes?
- Are environmental traits relevant in combat, exploration, both, or neither?

## 6. Classes and specialization

Classes should separately provide their own abilities and stat effects. The user initially proposed several familiar broad groups, which can act as upper-level class families.

| Working family | Example archetypes |
| --- | --- |
| Martial | Warrior, fighter, brawler, tank, guardian, berserker |
| Arcane | Mystic, mage, magician, warlock, wizard, sorcerer |
| Spiritual / Support | Healer, priest, monk, druid, holy archetypes |
| Guile / Skirmisher | Archer, rogue, assassin, trapper |

Family names and membership remain provisional. Holy/spiritual, monk/brawler, and ranged archetypes may overlap.

### Specialization options (exploratory)

- Select a broad class and then a subclass.
- Alternatively, choose primary and secondary disciplines, with combinations yielding hybrid archetypes.
- The earlier brainstorming suggested examples such as Martial + Spiritual = Paladin, Arcane + Martial = Battlemage, and Spiritual + Arcane = Shaman. These are examples, not finalized class mappings.
- Ancestry and class should be evaluated separately. Avoid assuming a species must take a particular class.

Whether a character retains a fixed starting class, changes class during their journey, or learns freely across class disciplines is undecided. Ability resource mechanics should depend on the class or ability. Candidate mechanics include mana, stamina, cooldowns, limited uses per battle or between rests, or combinations; no universal resource system or specific class-resource mapping is approved. No class roster, combat formulas, class resource systems or abilities are finalized. Prior assistant-generated Momentum, Instability, Harmony and Opportunity systems are intentionally not established requirements.

## 7. RPG, roguelike and party structure

The user likes roguelikes and is now leaning toward a roguelike/roguelite RPG, while the exact core gameplay is still undecided.

### Campaign objective and kingdom progression

The game has a tentative overarching win condition rather than being purely open-ended:
- Progress through approximately seven to nine kingdom-based levels or major stages.
- Defeat a boss in each required kingdom.
- Once the kingdom stages have been completed, confront a final antagonist/boss.

This is the approved high-level campaign structure, not a finalized plot. Each kingdom has a boss encounter; boss rewards, additional completion conditions and boss identities remain open. The nine existing world nations provide a working pool of candidate kingdoms, but the number, which are mandatory, and the relationship between a nation and a kingdom are not yet confirmed.

Key characters may be static, authored NPCs (e.g., rulers, important story characters, potential bosses), alongside dynamically generated characters elsewhere. Exact roles, personalities and story are undecided. The overarching plot, final antagonist identity, and what happens after completing the final boss (campaign end, continuing lineage, harder campaigns, new era or another outcome) remain unresolved; do not assume a finalized plot.

A kingdom boss must be defeated; the identity and meaning of that confrontation remain open. The boss may be a ruler, champion, or other antagonist, and other conditions such as resolving local conflicts or achieving recognition could be considered. Literal conquest or destroying a population is not assumed.

#### Alternative rulers and kingdom bosses

Each kingdom should have a pool of potential bosses/rulers, allowing the encounter and potentially leadership to vary between runs/generations rather than requiring the exact same adversary every time. The broad kingdom challenge and setting remain recognizable; its current inhabitants, leadership, encounter and relationships can vary. A new ruler may not know the player's descendant personally.

Examples suggested by the user include a bear, weasel or another member of the Ursine kingdom; rabbit, rat or mouse in the Rodent kingdom; and crocodile or frog-like candidates in an appropriate kingdom (the frog's final nation assignment remains open). These are illustrative, not finalized bosses or species placements.

Candidate implementation: author several distinct potential rulers/boss encounters per kingdom, then select one appropriate variant each time a run reaches that kingdom, with possible generational succession or prior-world-state influences. Ruler identities may offer distinct combat capabilities, personalities, tactics, story and faction attitudes. Whether variants are random, based on the passage of time, selected through events or determined by prior runs is undecided. Boss defeat may mean different things; a former ruler's survival, replacement or later return must remain narratively coherent.

The user referenced the general idea of alternate bosses within a recurring stage from existing roguelites. This is a structural inspiration only; characters, encounters, artwork and story will be original.

Open campaign questions:
- **Ancestry-dependent starting location:** Kingdom A refers to the first stage of a run, not a single fixed geographical kingdom. A predominantly feline protagonist starts in a Feline location; a predominantly avian descendant may instead start in an Avian location. This corrects the earlier misunderstanding in v0.11.
- A mixed-ancestry character could be close to multiple animal families; how the appropriate starting location is chosen (e.g., dominant affinity, player choice between plausible locations, family connections or another rule) is undecided.
- Beyond the starting location, the user is considering a partly predetermined sequence with some player choice and variation between lifetimes. Exact later kingdom order, branching and routing rules are unresolved.
- On death, run progression restarts at stage one rather than retaining completed stages in a run. Which permanent unlocks or discoveries carry over remains open. Whether the first combat stage/boss is always tied to the ancestry-appropriate starting nation is not explicitly decided.
- Are kingdoms revisitable, and which narrative/world consequences persist after death or a new generation?
- Are all kingdoms equally challenging or scaled according to progression?
- Is a final antagonist responsible for the conflicts, or a separate overarching threat?
- What determines completion of each kingdom and how does that unlock the final encounter?
- Which key NPCs are fixed versus procedurally generated?

### Narrative consistency and roguelite integration

The user wants a consistent overarching story that blends with tactical combat, the travelling party and roguelite elements. An approach to explore is a handcrafted campaign backbone combined with procedural journeys and variable encounters, rather than generating or resetting the entire plot indiscriminately.

| Layer | Candidate components |
| --- | --- |
| Authored campaign | Kingdom histories, important named NPCs, major conflicts, boss encounters, narrative milestones, final antagonist |
| Systemic journey | Random encounters, recruitment, travel decisions, items, mutations, companion relationships and optional events |
| Tactical encounters | Combat, terrain, positioning, party composition, objectives and encounter-dependent conditions |

Story decisions could determine whether a tactical encounter happens and how it begins. For example, diplomacy may avoid an encounter or grant assistance; a scout may discover an alternative approach; an unreliable companion may complicate the situation; prejudice may affect entry or the available route. These could translate into varying starting positions, ally availability, objectives and reinforcements. These are proposals, not approved combat rules.

An authored event system with conditional outcomes based on established world and character state is a candidate way to keep the story consistent without requiring a unique handwritten narrative for every party composition. Relevant state might include kingdom progress, NPC status, reputation, faction relations, available party roles, lineage and previous decisions.

Death restarts the next generation at stage one at a location associated with the new heir’s current ancestry. This does not yet determine whether the fictional world itself resets, whether characters remember earlier generations, or which story discoveries, flags, companion relationships and permanent unlocks persist. A consistent authored story must explain and accommodate this repeated campaign structure. The precise distinction between reset run progress and persistent narrative/lineage state is still open.

### Generational travel and belonging

The player has suggested that surviving companions could escort or bring an offspring to their new starting location. For example, a feline founder may produce a more avian heir, while the surviving companions could be predominantly canine. A new generation’s starting location can change without automatically changing the ancestry or loyalties of its companions.

Candidate world logic (not yet selected):
- An offspring is raised or receives sanctuary in an appropriate ancestral settlement, potentially escorted there by willing surviving companions (e.g., protector or attendant).
- Companions' right to visit or travel through a settlement is separate from whether they are viewed as members of its people. Outsider companions may face prejudice, interpersonal distrust, restrictions or diplomatic complications, but need not be automatically prevented from entering.
- Diplomatic relationships, reputation, the current protagonist's local ties, permits, a neutral border settlement or other narrative circumstances might provide workable access when a party consists mostly or entirely of outsiders.
- If nobody survives or chooses to accompany the heir, the fallback and/or local circumstances must still support a playable new generation.

Open questions: when an offspring moves to its new starting location, whether it grows up there before the next run, whether escorts are selected or simulated, who remains with the lineage, how mixed ancestry is resolved into a starting location, how party travel across hostile territories works, and what geography/narrative rules prevent a run from becoming impossible solely because of party ancestry.

### Travel and settlements

The player navigates between different towns and settlements, potentially across nations. The traversal mechanism has not been decided: a world map, connected routes, direct exploration or another approach are possible.

Potential travelling resources to manage (broadly supported; exact resource list and formulas open):
- Food and supplies.
- Wealth/currency.
- Health, fatigue and injuries.
- Equipment condition or durability.
- Morale, loyalty and party needs.

Larger travelling parties may require more upkeep while providing more capabilities and role coverage. Exact upgrade costs, resource consumption, resupply, scarcity, fatigue and consequences remain open.

The user wants to explore whether towns/cities can be directly navigated, visited and interacted with rather than only acting as abstract menu nodes. The exact model for navigating the overworld, choosing encounters, and moving through settlements remains unresolved; a branching journey structure and more freely explorable town/city locations could coexist. The user has not yet chosen a format.

Potential settlement activities:
- Meet inhabitants and potential companions. Candidate recruitment methods include encounters, taverns, rescues, persuading former adversaries, and quests. The user is open to a combination; exact recruitment and settlement interaction mechanics are not finalized.
- Learn from different animal ancestries and cultures.
- Find, purchase or receive items and equipment.
- Discover abilities, knowledge, encounters and opportunities for character development.

### Evolution and progression

The player controls a unique evolving lineage of mutant-like characters. The user prefers not to have explicit traditional character levels; progression should instead be explored through learned abilities, class specialization, individual skills, equipment, mutations and experiences. Whether skill ranks, experience behind the scenes, encounter reward choices or other progression measures are used remains open. Evolution occurs BOTH within a character’s lifetime, through adventure and progression, and across generations through parental inheritance and potential variation/mutation. The underlying lore, mutation acquisition, inheritance rules, potential trait loss, and exact mechanics remain undecided.

A proposed distinction is three independent types of progression:

| Progression | Meaning |
| --- | --- |
| Evolution | Change or develop biological characteristics and innate racial abilities |
| Class development | Learn techniques, combat abilities and specializations |
| Equipment | Acquire weapons, armour, accessories, artifacts or other items |

One illustrative possibility: a fox character develops protective reptilian scales after encountering a reptilian culture, then later develops wings or another trait. This is an example, not a finalized unlock mechanism.

The user has expressed interest in learning from different ancestries, collecting items and an evolutionary lineage. Multiple lifetime mutation sources are worth exploring: opportunities encountered during travel, boss rewards, items/potions, environmental exposure, training, or evolution-point spending. The user is open to a combination rather than one exclusive method; actual acquisition mechanics, costs, probabilities and balance remain undecided.

The extent of biological changes, how original ancestry ranges can be exceeded, and whether other mutants or NPCs have related capabilities are not decided.

#### Inheritance and reputation

The exact assets and abilities that carry between generations remain unresolved and may depend on circumstances. Ancestral biological inheritance and mutations are central, but class knowledge, equipment, wealth, reputation, party capacity, role assignments and other progression may follow different transfer rules.

#### Item inheritance and heirloom slots

The user proposed marking selected items to pass to a descendant, rather than automatically carrying the entire inventory across runs. Additional inheritance slots can be earned or unlocked through progression. This creates a potential choice about which equipment/artifacts are protected for the next generation.

Exact starting slot count, which items are eligible, when items can be marked/unmarked, whether slots themselves persist across generations, whether marked items are available immediately, whether additional restrictions exist and what happens to unmarked items are not decided. Permanent estates, headquarters, caravans or other persistent assets are not yet chosen; inherited items are the current concrete candidate.

A descendant should not automatically possess the predecessor's full individual reputation. An ancestor's actions, family name, relationships or local memories may influence the descendant's reception, while the descendant retains their own reputation and can establish new relationships. Whether and how that influence decays, the effect of a new ruler who has never met the lineage, and which individuals remember prior generations remain open.

### Lineage and reproduction

The player controls their own lineage, not simply a rotating succession of whichever party member survives. Player characters are mutants of some sort, capable of evolving and potentially passing traits on to future generations.

**Established design principle:** reproduction with a partner is beneficial, while asexual reproduction is available without any direct debuff or penalty. Asexual reproduction does not receive the additional partner-related benefits. The precise benefits and inheritance rules must be designed and balanced later.

| Mechanic | Partner reproduction | Asexual reproduction |
| --- | --- | --- |
| Availability | Requires finding a compatible, willing partner | Independent of finding a partner |
| Core outcome | Continues the player's lineage | Continues the player's lineage |
| Partner benefits | Receives additional benefits; details TBD | Does not receive additional partner benefits |
| Direct stat penalty for method | None specified | Explicitly none |
| Inheritance | Potential to combine parent ancestries and introduce new traits | Potential to preserve existing ancestry and traits |
| Social implications | Possible relationship/family connections across nations | No new partner connection |

The suggested inheritance and social effects in the last two rows are proposals, not approved rules. Do not assume specific partner compatibility restrictions, stat buffs, greater mutation probability, offspring counts, inheritance percentages, reproduction timing or romance mechanics.

#### Heir availability and reproductive variety

The user is exploring a system where longer-lived protagonists can produce more potential heirs, and different animal ancestries may influence offspring quantity and/or variety. A rabbit-like character might produce more potential descendants over a given portion of a run than an ancestry with a lower reproductive quantity. A player could complete several kingdoms with only a few potential heirs, or create many during that time depending on ancestry and circumstances.

Prefer interpreting this as differences in quantity, timing and/or variety of available heirs, rather than inherent offspring quality. No exact rates, offspring counts, trade-offs, cooldowns or balancing rules have been approved. More offspring could provide more choices of traits or starting builds when selecting a successor, but the heir selection interface and inheritance mechanisms remain open. Partner reproduction is beneficial without adding a direct penalty for asexual reproduction, as previously established.

Assignment of a potential partner is not a guarantee of reproduction: willingness/relationship factors matter. Asexual reproduction remains an independent route.

#### No-heir fallback

The user is leaning toward an asexual reproductive/continuation mechanism if the character dies without an available heir, rather than necessarily ending the lineage entirely. Producing offspring during the run should still be preferable, including a greater selection of heirs and/or potential partner benefits. These advantages are candidate design elements, not finalized numbers or mechanics.

Preserve the established rule that asexual reproduction carries no direct debuff. A fallback may lack the extra benefits of pre-existing heirs or partner reproduction without imposing a direct stat penalty. How and when the fallback occurs (automatic successor, stored biological material, other mutant mechanism), how its inheritance is determined, and whether a fallback is always available remain open.

Questions to resolve:
- How does the player reproduce, select or meet a partner and create an offspring?
- When can a descendant take over? Is reproduction required during the current character's lifetime?
- Define the preferred asexual fallback mechanism if the current character dies without an existing descendant; exact mechanics remain open.
- How are traits, class knowledge, equipment, mutations and reputation inherited?
- Are partner options affected by ancestry, social prejudice, relationships or location?
- New traits and evolution occur during life and through inheritance; which mutations arise through each reproductive method is still open.
- How does time or level progression affect heir availability, reproductive quantities and variety?
- Will the player choose among available heirs, and what happens to unselected descendants?
- Which partner benefits create meaningful choices without making asexual reproduction invalid?

### Death and run structure

The player's own lineage continues across generations; death is not yet defined as inevitable or routine. Taking over an unrelated surviving companion is not the intended succession mechanism. Death starts a new run at stage one at an ancestry-appropriate location with a descendant, not at the previous character’s death location. The new descendant's ancestry may change which geographical kingdom or settlement is the first location. Surviving companions might escort the heir, depending on loyalty and other circumstances; transition mechanics remain open. Variation in the later kingdom sequence is still open.

The current preference is not to provide a consequence-free voluntary retirement that switches to a descendant. If the player deliberately chooses to die/end the current character's life within the fictional game, the ordinary in-game death consequences should still apply. Exact ways a run ends and the timing system remain open.

Ageing is a preferred concept: time may pass between runs/generations, and long-serving companions may age and eventually die naturally after surviving multiple generational transitions. No exact number of years per run, ancestry-specific lifespans, maturation rates, ageing formulas or whether time also advances during travel have been established. The user used ten deaths as an illustrative example, not a fixed lifespan or death threshold.

Other unresolved aspects: timing of death, whether an ordinary defeat is fatal, the world's persistence, what resources and discoveries transfer, and the detailed asexual fallback for death before producing an available heir. Earlier generic options such as injury or loss of expedition progress may still be evaluated as defeat mechanics, but must fit the lineage model.

### Tactical gameplay and travel

The user has selected party-based tactical combat after comparing it with real-time action roguelikes. Some ordinary encounters may be resolved without combat through negotiation, stealth, bribery, intimidation, avoidance, retreat or other choices. The kingdom boss encounters must still be fought/defeated; exact victory conditions and alternative non-boss resolutions remain open. The player begins alone and later recruits a party. Individual initiative is the preferred turn ordering approach, potentially calculated from speed and other modifiers. The user selected a **hexagonal grid** for tactical battlefields, with environmental mechanics that allow racial/ancestral traits to matter.

A simple movement allowance plus one action per turn is a candidate starting prototype, not a finalized system. The user is unsure whether one action, move-and-act or another action economy is best. Movement distances, ability types, action points, terrain rules, elevation, weather, darkness, initiative ties, enemy attack telegraphing and final combat party size remain undecided.

| Candidate | Gameplay approach |
| --- | --- |
| Turn-based tactics (XCOM-style reference) | Directly control party members with movement, positioning and abilities on discrete turns |
| Real-time with pause (FTL-style reference) | Concurrent party actions with pausing to issue commands and coordinate |
| Real-time action (Hades / Isaac-style references) | Direct control of the protagonist's movement and attacks; if companions participate, their control/AI needs design |

References describe gameplay genres only, not an intention to recreate those games. The following alternatives were considered before selecting party-based tactics. Turn-based tactics and real-time with pause remain possible implementations within that direction; direct real-time action is not the current combat direction. Comparative development difficulty is context dependent.

Environmental mechanics are supported because racial abilities should meaningfully interact with the battlefield. Candidate tactical interactions: aquatic characters navigating water, avian characters crossing obstacles, small characters entering tight spaces, heavy characters displacing obstacles, and nocturnal characters interacting differently with darkness. These illustrate possible gameplay effects of ancestry; none is a requirement.

Other gameplay styles considered include traditional turn-based combat, action combat, deckbuilding, real-time with pause, traditional tile/turn-based roguelike exploration, action platforming and auto-battling. Party-based tactical combat is selected. Individual initiative is preferred; detailed timing and action rules remain open. The other gameplay styles are retained here only as prior brainstorming.

Travel could use a branching route map, freely navigated overworld, tile-based map or persistent world separate from tactical encounters. Town-to-town travel remains established; presentation and encounter transitions are open.

### Party and campaign structure

A candidate direction is a persistent world or roster with randomized expeditions, character recruitment, progression, and emergent stories. The player develops their own lineage as the central character across generations. Start alone with one customized protagonist; companions are recruited during the journey rather than created as a starting party.

#### Travelling party versus combat party

The travelling party is separate from the active battle party:
- Travelling party capacity can be upgraded over the course of play. Exact initial maximum, upgrade source and capacity limits remain open.
- The active combat party is expected to be roughly four characters (provisional). Which party members participate, reserve mechanics, encounter exceptions and whether the protagonist counts within the limit need to be finalized.
- Travelling party members can contribute through non-combat roles or be unassigned. They need not participate in every battle.
- A companion can permanently die or leave, including due to insufficient loyalty. Exact injury/defeat/departure checks, risk to reserve companions, and replacement rules are open.
- Which companions and travelling party capacity upgrades persist between runs is unresolved.

### Travelling party roles

Introduce roles within the travelling party that describe a companion's relationship to the protagonist and/or responsibilities outside tactical combat. These roles are independent of class. A mage could be a negotiator, a warrior could be a partner, and a protector does not need to belong to a dedicated tank/guardian class.

User-suggested roles:
- **Partner:** A willing relationship relevant to reproduction and the player's family lineage. Exact partnership requirements and whether a partner must be an active combat companion are open.
- **Protector:** The protagonist's primary personal bodyguard; not a combat class.
- **Negotiator:** Potentially represents the party in social and diplomatic interactions.
- **Advisor:** Potentially offers guidance, information and recommendations.
- **Page / Assistant / Squire / Attendant:** A personal aide or attendant who may handle daily duties, errands, messages, personal equipment, or preserve the lineage’s history. Final title, narrative role and gameplay effects are undecided.
- **Navigator:** Helps guide the party between locations, including route planning and avoiding travel difficulties. Navigation competence is not determined by ancestry alone; aquatic adaptation may help in water, but a more skilled navigator of another ancestry may outperform a less skilled aquatic character.

Additional candidate roles (not approved): scout, quartermaster, medic.

Roles may have both narrative and gameplay implications. For example, a negotiator's ancestry, reputation or prejudices might affect a meeting with a kingdom; the protector may affect security or how some events play out; an advisor's background and personal motivations may shape their advice. A partner may affect family and generational relationships. These are illustrative, not fixed mechanics.

Role assignment rules:
- The player may assign companions to travelling roles.
- Each role has at most one occupant, and each companion can occupy at most one role; no doubling up.
- Companions may remain unassigned, and roles may be vacant.
- Assigning a role does not guarantee competence, appropriate advice, or cooperation. A poor advisor may provide unreliable or no advice; design the role's usefulness around relevant skills, context and willingness.
- Assigning a potential partner does not establish an actual relationship or guarantee offspring; willingness is required.
- A travelling role can be held by a companion outside the active combat party.

Open role-design questions:
- When and how can roles change during a journey?
- Can or should the NPC refuse an assigned responsibility, or simply perform it poorly?
- What benefits, costs, skill checks and story choices are tied to each role?
- How do loyalty, values, knowledge and personal motives affect how roles are performed?
- What happens to a role and its narrative obligations after death, departure or a generational transition?

### Contextual modifiers and shared resolution model

Design activities and interpersonal outcomes around multiple relevant factors rather than hardcoding ancestry or class as the sole determinant of success. This principle applies to travel, negotiation, speech, loyalty, tactical combat and other systems. A character's role determines who performs or influences an activity; the role itself does not establish competence.

Candidate sources of modifiers:
- Individual skill/proficiency (e.g., navigation, speech, negotiation).
- Ancestry and biological traits, including environmental adaptations.
- Class abilities, background and lived experience.
- Personality, motivations, values and personal relationships.
- Reputation, loyalty, faction and cultural attitudes.
- Equipment, resources, physical condition and situational/environmental context.
- Other characters' contributions, when relevant.

Example: an aquatic character may receive a water-environment advantage while navigating, but an experienced navigator of another ancestry could outperform them through higher navigation skill and relevant experience or equipment.

Negotiation may involve speech skill, cultural knowledge, reputation, applicable language/background, the other person's dispositions and present circumstances. Loyalty may influence willingness or behaviour and may itself evolve in response to relationships, choices, outcomes, motives and history. Competence and willingness are distinct: a skilled but disloyal companion might not act in the party's interests.

A common data-driven way to evaluate base competence plus relevant contextual modifiers is a candidate implementation. Modifiers may be positive, negative, conditional or absent; do not assume that every factor influences every activity. Whether outcomes use deterministic calculations, random checks, thresholds, branching logic or another method is undecided, as are stats, weights, caps, display rules and progression formulas.

### Companion loyalty and relationships

Companions may stay with the player's lineage following the current protagonist's death or choose to leave. Loyalty is not necessarily a single score; a companion may have different attachments to:
- The individual protagonist
- The player's family/lineage
- Other party members
- A shared cause or faction/nation
- Their own interests

A companion loyal to the deceased person might leave, while someone loyal to the lineage or another companion may remain. Relationship history, reputation, shared experiences, choices, personality and prejudice could influence these reactions. Companions can permanently die or depart due to low loyalty or other circumstances.

For player-facing interpersonal information, prefer qualitative status labels (e.g., very low, low, neutral, high, very high) rather than precise displayed numerical loyalty. Numeric underlying values are a likely implementation option. Exact thresholds, hidden information, uncertainty, exceptions and which attributes use qualitative or numeric display are open.

Open questions:
- What is the final combat cap (approximately four is the current preference), initial travelling capacity, and upgrade progression?
- Are companions named/hand-authored, procedurally generated, or a mixture?
- How are loyalty, friendship, rivalries and personal values computed and translated into qualitative player-facing statuses?
- Which companions stay after death or a generational transition, and can they be found again?
- What is randomized per run (characters, encounters, levels, loot, quests)?
- Is there a crafted story, emergent narrative, or both?
- Which species and classes are playable, recruitable or NPC-only?

## 8. Presentation and implementation

The current preference is a 2D RPG. Pixel art is the provisional starting direction, not the final selected visual style. The user wants to iterate on several aesthetics, including other styles that may prove more appealing, and is concerned about generic or low-quality AI-generated artwork. The intended early use of AI is for concept work and potentially temporary prototype assets, not a requirement that final production art be AI-generated. The option of hiring a human artist later should be preserved.

Desired tone: a mixture of humour, fantasy adventure and serious themes; the animal setting should not automatically imply a children's game.

### Presentation and asset flexibility

A key user requirement is that the eventual art style can be changed without rewriting the gameplay. Candidate implementation guidelines:
- Separate game-world coordinates, hex geometry and combat rules from pixel dimensions and sprite layout.
- Keep character semantics (ancestry, morphology, equipment and traits) distinct from the visual definition/asset mapping.
- Use replaceable art bundles and presentation components for sprites, animation, portraits, tile art, effects and UI styles.
- Explore modular visual anatomy/appearance components without assuming a final production pipeline.
- Use original temporary or AI-assisted concept art where appropriate, and retain the ability to replace it with artist-created assets later.

Exact camera perspective, pixel resolution, art aesthetic, sprite/animation formats and commissioned-art pipeline remain undecided.

Potential implementation:
- Godot (.NET/C#), leveraging existing C# development experience.
- Visual Studio and/or Godot's editor.
- Codex-assisted development.
- Data-driven definitions for ancestry, traits, nations, classes, abilities and encounters.
- Keep core game rules separate from presentation where practical to support automated tests.
- Local save files initially; avoid adding a database before a clear need.

A small vertical slice or standalone combat prototype was suggested earlier. The prototype scope and engine choice are not yet approved. In particular, a modular 2D character art system may be important if animal traits can be combined freely.

## 9. Next design topics

1. Define how ancestry customization actually works (fixed species, hybrid blending, 2D trait space, or a combination).
2. Define which stats and racial abilities exist, without balancing them prematurely.
3. Decide how class families and subclasses are structured.
4. Decide the core gameplay format, town-to-town travel, RPG/roguelike balance, and the role of death.
5. Establish the character/party creation model.
6. Decide which nations and species are playable.
7. Define a feasible 2D visual style and first prototype.
8. Design shared character generation rules and ancestry value ranges.
9. Decide how characters evolve, learn from other ancestries, acquire items, and retain progress.
10. Define inheritance, timing of reproduction, partner benefits, and succession when a character dies.
11. Define tactical party composition and the loyalty/relationship model.
12. Design cultural tensions and individual dispositions as separate influences on social gameplay.
13. Define kingdom boss encounters, completion criteria, progression order, cross-generation persistence, key characters and the final boss structure.
14. Design party-based tactical combat: timing model, movement/positioning, action economy, terrain, party size, starting solo encounters and control of recruited companions.
15. Define non-combat travelling roles, assignment rules, relationship requirements and narrative/gameplay implications.
16. Design the authored story backbone, procedural journey/event system, tactical encounter conditions and narrative persistence across generations.
17. Define shared resolution rules, competency/skill model, contextual modifier representation, relationship and loyalty influences, and qualitative status labels.
18. Design the asexual no-heir fallback, reproduction quantities/variety, heir selection, mixed ancestry representation and persistent versus reset progression. Define ancestry-dependent starting locations, generational travel/escort logic, and how each society recognizes outsiders and mixed-ancestry characters.
19. Establish travelling capacity upgrades, combat party selection, initiative, hex-grid movement/terrain and action economy.
20. Define ageing/time progression, succession between kingdom rulers and authored encounter variants, and how reputation and other resources transfer.
21. Define the prototype movement/action rules, class flexibility and lifetime mutation acquisition mechanisms.
22. Refine core stats, skills, level-free progression, class-specific ability resources and selective heirloom inheritance.
23. Decide town exploration and recruitment interactions, non-combat encounter resolution, campaign plot/end-state and prototype art iterations while preserving visual asset replaceability.

## 10. Change log

- 2026-12-17 — v0.1: Initial record of the anthropomorphic fantasy setting, nine working nations, grouping decisions, class-family ideas, racial abilities/stat modifiers, ancestry customization and hybrid ideas, possible roguelike structure, and likely 2D presentation.

- 2026-12-17 — v0.2: Added range-based character generation and procedural NPC concepts; clarified the preferred roguelike direction and settlement travel; documented exploratory biological evolution, class and equipment progression, and unresolved death/run mechanics.

- 2026-12-17 — v0.3: Established the evolving mutant lineage and no-penalty asexual reproduction principle; recorded partner reproduction benefits (exact buffs TBD), tactical party-based gameplay direction, companion loyalty across generations, cultural prejudice and individual personality, and remaining succession/death questions.

- 2026-12-17 — v0.4: Established the campaign's provisional structure of seven to nine kingdom stages leading to a final boss; recorded likely authored key characters alongside procedural NPCs and unresolved questions around kingdom completion and progression.

- 2026-12-17 — v0.5: Confirmed a solo starting protagonist with companions recruited during travel, a boss encounter for each kingdom, and reopened combat format (turn-based tactical, real-time with pause, or real-time action).

- 2026-12-17 — v0.6: Selected party-based tactical combat as the core direction; preserved the distinction between the confirmed genre and undecided tactical rules.

- 2026-12-17 — v0.7: Introduced travelling party roles independent of combat classes, including the user-suggested partner, protector, negotiator and advisor; recorded possible narrative implications and unresolved assignment rules.

- 2026-12-17 — v0.8: Added a page/assistant/squire role and the goal of integrating a consistent campaign narrative with variable journeys and tactical encounters; recorded an authored-plus-procedural story model and cross-generation persistence as candidate approaches.

- 2026-12-17 — v0.9: Added Navigator as a travelling party role and established a multi-factor contextual modifier principle spanning ancestry, individual competence, environment, speech, negotiation, loyalty and other systems; all exact formulas remain open.

- 2026-12-17 — v0.10: Recorded the preferred first-kingdom reset on death, ancestry-dependent heir quantity/variety concepts and lifetime plus inherited evolution. Established expandable travelling capacity and distinct approximate four-member combat party, individual initiative preference, one companion per role/one role per companion, permanent death/departure consequences, qualitative relationship displays, and unresolved partially variable kingdom routes.

- 2026-12-17 — v0.11: Clarified that Kingdom A is fixed for every run regardless of ancestry; recorded mixed ancestry affinities and varying social perceptions across generations, plus the preferred asexual fallback for no-heir death without direct penalties. Later kingdom routing and fallback mechanics remain open.

- 2026-12-17 — v0.12: Corrected v0.11: Kingdom A is the first stage of a run, not a fixed geographical kingdom. Starting locations vary by the protagonist’s ancestry; surviving companions may escort an heir. Documented open world-logic questions for outsider-heavy parties and mixed-ancestry heirs.

- 2026-12-17 — v0.13: Selected hexagonal tactical battlefields; recorded terrain/ancestry interactions, tentative movement plus one action, unresolved class flexibility and multiple possible mutation sources, partial/contextual inherited reputation, companion ageing, no consequence-free retirement, alternate kingdom bosses/rulers across generations, and travelling resources. Exact formulas, roster, action rules and time scale remain open.

- 2026-12-17 — v0.14: Added the working core stat set; class-dependent ability resources and preference against traditional levels; open town/city exploration and varied recruitment; optional non-boss combat with required kingdom boss fights; selective heirloom/inheritance slots; unset plot/end-state; replaceable pixel-art-first prototype direction, potential human artist production workflow, and mixed humorous/adventurous/serious tone.

## Document maintenance

Update this document as decisions are made. Clearly distinguish user-approved decisions, working preferences, proposals and unresolved questions. Preserve prior decisions unless revised; do not silently turn examples into requirements.
