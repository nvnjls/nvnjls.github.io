# Cricket Manager — MVP

The MVP proves a complete offline, single-player T20 club-management loop.

> Create a club → prepare a team → play a match → understand the result → improve the club → complete a season → progress to the next season.

## Priority 0 — Production foundations

- [ ] Approve the MVP scope and defer features listed in `expansion.md`
- [ ] Add save-data versioning and migrations
- [ ] Add safe recovery for missing, corrupt, or incompatible saves
- [ ] Remove production dependencies on `TestStory` classes and prefabs
- [ ] Create Edit Mode test assemblies for simulation and persistence

## Priority 1 — Complete the match experience

- [x] Pre-match team, pitch, and weather display
- [x] Playing XI and bowling-order management
- [x] Toss and bat/bowl decision
- [x] Ball-by-ball T20 simulation engine
- [x] Batting- and field-aggression controls
- [ ] Live score, wickets, overs, and target
- [ ] Current striker, non-striker, and bowler
- [ ] Recent-delivery display
- [ ] Live commentary feed
- [ ] Batting and bowling scorecards
- [ ] First-innings summary and chase transition
- [ ] Simulation speed controls
- [ ] Manual next-bowler selection
- [ ] Post-match result screen
- [ ] Top-performer and player-of-the-match display
- [ ] Match rewards
- [ ] Reliable match → save → updated-menu transition

### Match completion criteria

- [ ] A player can understand what happened in every innings
- [ ] Tactical controls have measurable effects on outcomes
- [ ] A match cannot complete or reward the player twice
- [ ] Closing and reopening the game cannot corrupt match progress

## Priority 2 — Stable league and season loop

- [x] Four league tiers
- [x] Round-robin schedule generation
- [x] AI match simulation
- [x] League standings
- [x] Qualifier 1, Eliminator, Qualifier 2, and Final
- [x] Promotion and relegation
- [ ] Correct and documented standings tie-breakers
- [ ] All qualification and elimination paths validated
- [ ] Season summary and awards
- [ ] Correct next-season reset
- [ ] Ten-season automated simulation test
- [ ] Save/load round-trip tests
- [ ] Deterministic match-seed tests

## Priority 3 — Meaningful conditions and tactics

- [x] Team home-pitch generation
- [x] Match pitch display
- [x] Weather generation and display
- [ ] Store weather in `MatchDetails`
- [ ] Flat, green, dry, and dead pitch modifiers
- [ ] Sunny, overcast, humid, windy, and wet weather modifiers
- [ ] Explain condition effects in the pre-match screen
- [ ] Show recommended player types for the conditions
- [ ] Show opponent strengths and weaknesses
- [ ] Balance-test every pitch/weather combination

## Priority 4 — Player lifecycle

- [x] Player age, ratings, potential, rarity, form, stamina, and morale data
- [ ] Increment every active player's age once per season
- [ ] Develop young players toward potential
- [ ] Stabilize prime-age players
- [ ] Decline older players using configurable curves
- [ ] Apply end-of-season retirement rules
- [ ] Fill AI roster vacancies after retirement
- [ ] Reduce stamina through workload and restore it through rest
- [ ] Update form from recent performance
- [ ] Make form and stamina affect match performance
- [ ] Add simple injuries and recovery
- [ ] Validate player populations over twenty simulated seasons

## Priority 5 — Basic development and recruitment

- [ ] Add training points as a saved resource
- [ ] Award training points through matches or seasons
- [ ] Train one player's batting, bowling, or fielding
- [ ] Enforce potential caps and diminishing returns
- [ ] Add a basic Youth Academy prospect list
- [ ] Sign a youth prospect into an available roster slot
- [ ] Enforce squad-size and Playing XI validity
- [ ] Make AI teams replenish invalid rosters

## Priority 6 — Basic club economy

- [ ] Add saved bank balance and fans
- [ ] Award bank and fans from matches and seasons
- [ ] Add clear transaction history or reward feedback
- [ ] Add simple recruitment and training costs
- [ ] Prevent invalid negative balances
- [ ] Balance one complete Amateur season

## Priority 7 — MVP interface and mobile quality

- [ ] Home dashboard with next match, squad, training, recruitment, league, and finances
- [ ] First-season tutorial
- [ ] Loading and simulation-progress states
- [ ] Empty and error states
- [ ] Save-in-progress indicator
- [ ] Settings for music, SFX, and haptics
- [ ] Safe-area and common mobile aspect-ratio validation
- [ ] Pause, resume, background, and termination handling
- [ ] Target-device memory, battery, and performance checks

## MVP release gate

The MVP is ready for external testing only when a new player can:

- [ ] Create and identify their club
- [ ] Understand the main dashboard
- [ ] Select a valid Playing XI and bowling order
- [ ] Make a meaningful condition-based team decision
- [ ] Complete and understand a T20 match
- [ ] Review the result and receive rewards
- [ ] Train or recruit a player
- [ ] Complete a full season
- [ ] Experience player aging and development
- [ ] Restart the application without losing or duplicating progress

