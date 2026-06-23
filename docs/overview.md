# Coop Tower Defence Rogue-Lite: Next Steps

## Game Concept

You’re making a **co-op tower defence rogue-lite**, likely with an **indie-style scope**, aiming eventually for **Steam**.

Core idea so far:

- **2-player campaign**
- Around **25 missions**
- **Randomly generated survival maps**
- Players gain **XP while playing**
- XP unlocks **new defences and upgrades**
- **Medieval theme**
- Possible **attacker mode**, where players send waves against AI defences
- Separate **attacker campaign** with its own XP/progression
- Possible **versus mode**, either **1v1** or **2v2**
- D&D themed
  - NPCs/Towers can have feats / abilities
  - D&D theme maybe doesn't apply to things like spike traps
  - Enemies from the D&D world, goblins, orcs, dragons etc - Monster index
- Don't want damage to towers, but can have walls/barricades that have HP, similar to Orcs must die
- Lose condition - keep HitPoints reaches 0
- Win condition - Survive all waves
- Just towers, no player character
- Can enter a tower and control it
- Placeable warriors/characters running around fighting enemies
- Can also enter placeable warriors (1st person)


---

## Recommended Immediate Next Step

Don’t build the whole game first.

Start with a **small vertical slice**:

One playable mission with:

- 1 basic map
- 1 player-controlled defender setup
- 2–3 tower/defence types
- 2–3 enemy types
- Basic waves
- XP gain
- One simple upgrade/unlock
- Win/lose condition

The goal is to prove the game is actually fun before expanding.

---

## Engine / Tools Discussion

We talked about engines and lighter alternatives:

### Unity

Good for:

- Steam games
- 2D
- Stylized 3D
- Co-op systems
- Tower defence mechanics
- Roguelite progression

Unity has a free tier depending on revenue/funding.

### Godot

Good for:

- Indie games
- Lightweight development
- 2D games
- Smaller teams
- Free/open-source workflows

### Phaser / HTML5 Canvas / JavaScript

Good if you want to avoid a big engine install and make something browser-based.

### SDL / C++ / Lower-Level Libraries

Gives more control, but is harder and slower to build with.

---

## Practical Recommendation

For your idea, the best practical options are probably:

1. **Unity**
2. **Godot**

Unless you specifically want to code everything closer to vanilla JavaScript.

---

## Scope Advice

Your full idea is big, so build it in stages.

### Stage 1: Defender Prototype

Build the basic tower defence game first.

Include:

- A simple map
- Enemy pathing
- A few towers
- Basic waves
- Win/lose condition

### Stage 2: XP and Unlocks

Add progression:

- Player XP
- Unlockable towers
- Unlockable upgrades
- Basic post-mission rewards

### Stage 3: Co-op

Add 2-player functionality after the single-player loop works.

Focus on:

- Shared resources or separate resources
- Shared XP or individual XP
- Player roles
- Co-op building/upgrade rules

### Stage 4: Campaign Structure

Add the larger campaign framework:

- Mission select
- 25-mission structure
- Increasing difficulty
- New enemy types
- New map variations
- Persistent progression

### Stage 5: Attacker Mode

Add the mode where players send waves against AI defences.

This should have:

- Separate XP tracker
- Unlockable attacking units
- Unit upgrades
- AI defender behaviour

### Stage 6: Versus Mode

Add PvP last.

Possible versions:

- **1v1**
- **2v2**
- Defender vs attacker
- Both sides defending and attacking simultaneously

---

## Main Takeaway

Start small.

Build **one fun playable mission** before worrying about the full campaign, attacker mode, versus mode, or Steam release.

Once the core loop feels good, expand from there.